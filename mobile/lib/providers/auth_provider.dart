import 'dart:convert';
import 'package:flutter/material.dart';
import 'package:flutter_secure_storage/flutter_secure_storage.dart';
import '../services/api_service.dart';

class AuthProvider with ChangeNotifier {
  bool _isAuthenticated = false;
  Map<String, dynamic>? _user;
  final _storage = FlutterSecureStorage();

  bool get isAuthenticated => _isAuthenticated;
  Map<String, dynamic>? get user => _user;

  AuthProvider() {
    _restoreSession();
  }

  Future<void> _restoreSession() async {
    final token = await _storage.read(key: 'eproject_token');
    if (token != null) {
      _decodeToken(token);
      _isAuthenticated = true;
      notifyListeners();
    }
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
      if (token != null) {
        await _storage.write(key: 'eproject_token', value: token);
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
    await _storage.delete(key: 'eproject_token');
    _isAuthenticated = false;
    _user = null;
    notifyListeners();
  }
}