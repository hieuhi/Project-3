import 'dart:convert';
import 'package:flutter/material.dart';
import 'package:flutter_secure_storage/flutter_secure_storage.dart';
import '../services/api_service.dart';

class AuthProvider with ChangeNotifier {
  bool _isAuthenticated = false;
  Map<String, dynamic>? _user;
  final _storage = const FlutterSecureStorage();

  bool get isAuthenticated => _isAuthenticated;
  Map<String, dynamic>? get user => _user;

  AuthProvider() {
    ApiService.onSessionExpired = _clearLocalState;
    _restoreSession();
  }

  void _clearLocalState() {
    _isAuthenticated = false;
    _user = null;
    notifyListeners();
  }

  bool _isTokenExpired(String token) {
    try {
      final parts = token.split('.');
      if (parts.length != 3) return true;
      final normalized = base64Url.normalize(parts[1]);
      final payload = jsonDecode(utf8.decode(base64Url.decode(normalized)));
      final exp = payload['exp'];
      if (exp is int) {
        final expiry = DateTime.fromMillisecondsSinceEpoch(exp * 1000);
        return DateTime.now().isAfter(expiry);
      }
      return false;
    } catch (_) {
      return true;
    }
  }

  Future<void> _restoreSession() async {
    var token = await _storage.read(key: ApiService.tokenKey);
    if (token == null) return;

    if (_isTokenExpired(token)) {
      final refreshed = await ApiService.tryRefreshToken();
      if (!refreshed) {
        _clearLocalState();
        return;
      }
      token = await _storage.read(key: ApiService.tokenKey);
      if (token == null) return;
    }

    _decodeToken(token);
    _isAuthenticated = true;
    notifyListeners();
  }

  void _decodeToken(String token) {
    try {
      final parts = token.split('.');
      if (parts.length != 3) return;
      final normalized = base64Url.normalize(parts[1]);
      final payload = jsonDecode(utf8.decode(base64Url.decode(normalized)));
      _user = {
        'username': payload["http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name"],
        'email': payload["http://schemas.xmlsoap.org/ws/2005/05/identity/claims/emailaddress"],
        'role': payload["http://schemas.microsoft.com/ws/2008/06/identity/claims/role"],
      };
    } catch (e) {
      _user = null;
    }
  }

  Future<String?> login(String username, String password) async {
    try {
      final res = await ApiService.post('/api/Auth/login', {
        'username': username,
        'password': password,
      });

      final token = res['token'];
      final refreshToken = res['refreshToken'];
      if (token != null) {
        await _storage.write(key: ApiService.tokenKey, value: token);
        if (refreshToken != null && refreshToken.toString().isNotEmpty) {
          await _storage.write(
              key: ApiService.refreshTokenKey, value: refreshToken.toString());
        }
        _decodeToken(token);
        _isAuthenticated = true;
        notifyListeners();
        return null;
      }
      return 'No token received from server.';
    } catch (e) {
      return e.toString().replaceFirst('Exception: ', '');
    }
  }

  Future<void> logout() async {
    try {
      await ApiService.post('/api/Auth/logout', {});
    } catch (_) {
      // Best-effort server-side token revocation
    }
    await _storage.delete(key: ApiService.tokenKey);
    await _storage.delete(key: ApiService.refreshTokenKey);
    _clearLocalState();
  }
}
