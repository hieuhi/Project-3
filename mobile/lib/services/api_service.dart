import 'dart:convert';
import 'package:flutter/foundation.dart';
import 'package:flutter_secure_storage/flutter_secure_storage.dart';
import 'package:http/http.dart' as http;

class ApiService {
  // Note: 10.0.2.2 is the host machine's IP address when running on the Android Emulator
  static const String baseUrl = String.fromEnvironment(
    'API_BASE_URL',
    defaultValue: 'http://10.0.2.2:5186',
  );
  static const storage = FlutterSecureStorage();
  static const String tokenKey = 'eproject_token';
  static const String refreshTokenKey = 'eproject_refresh_token';

  static VoidCallback? onSessionExpired;
  static Future<bool>? _refreshFuture;

  static const List<String> _noRefreshPaths = [
    '/api/Auth/login',
    '/api/Auth/refresh',
    '/api/Auth/logout',
  ];

  static String resolveImageUrl(String? url) {
    if (url == null) return '';
    final trimmed = url.trim();
    if (trimmed.isEmpty) return '';
    if (trimmed.startsWith('http://') || trimmed.startsWith('https://')) {
      return trimmed;
    }
    return '$baseUrl${trimmed.startsWith('/') ? '' : '/'}$trimmed';
  }

  static Future<Map<String, String>> _getHeaders() async {
    final token = await storage.read(key: tokenKey);
    final headers = {
      'Content-Type': 'application/json',
      'Accept': 'application/json',
      'X-Client-Type': 'mobile',
    };
    if (token != null) {
      headers['Authorization'] = 'Bearer $token';
    }
    return headers;
  }

  static bool _shouldAttemptRefresh(String endpoint) {
    final lower = endpoint.toLowerCase();
    return !_noRefreshPaths.any((p) => lower.startsWith(p.toLowerCase()));
  }

  static Future<bool> tryRefreshToken() {
    _refreshFuture ??= _doRefreshToken().whenComplete(() {
      _refreshFuture = null;
    });
    return _refreshFuture!;
  }

  static Future<bool> _doRefreshToken() async {
    final refreshToken = await storage.read(key: refreshTokenKey);
    if (refreshToken == null || refreshToken.isEmpty) {
      return false;
    }

    try {
      final response = await http
          .post(
            Uri.parse('$baseUrl/api/Auth/refresh'),
            headers: {
              'Content-Type': 'application/json',
              'Accept': 'application/json',
              'X-Client-Type': 'mobile',
            },
            body: jsonEncode({'refreshToken': refreshToken}),
          )
          .timeout(const Duration(seconds: 20));

      if (response.statusCode >= 200 && response.statusCode < 300) {
        final data = jsonDecode(response.body);
        final newToken = data['token']?.toString();
        final newRefresh = data['refreshToken']?.toString();
        if (newToken != null && newToken.isNotEmpty) {
          await storage.write(key: tokenKey, value: newToken);
          if (newRefresh != null && newRefresh.isNotEmpty) {
            await storage.write(key: refreshTokenKey, value: newRefresh);
          }
          return true;
        }
      }
    } catch (_) {
      // Refresh failed
    }

    await storage.delete(key: tokenKey);
    await storage.delete(key: refreshTokenKey);
    onSessionExpired?.call();
    return false;
  }

  static Future<dynamic> get(String endpoint, {bool retried = false}) async {
    final response = await http
        .get(
          Uri.parse('$baseUrl$endpoint'),
          headers: await _getHeaders(),
        )
        .timeout(const Duration(seconds: 20));

    if (response.statusCode == 401 &&
        !retried &&
        _shouldAttemptRefresh(endpoint)) {
      if (await tryRefreshToken()) {
        return get(endpoint, retried: true);
      }
    }

    return _handleResponse(response);
  }

  static Future<dynamic> post(
    String endpoint,
    Map<String, dynamic> body, {
    bool retried = false,
  }) async {
    final response = await http
        .post(
          Uri.parse('$baseUrl$endpoint'),
          headers: await _getHeaders(),
          body: jsonEncode(body),
        )
        .timeout(const Duration(seconds: 20));

    if (response.statusCode == 401 &&
        !retried &&
        _shouldAttemptRefresh(endpoint)) {
      if (await tryRefreshToken()) {
        return post(endpoint, body, retried: true);
      }
    }

    return _handleResponse(response);
  }

  static Future<dynamic> put(
    String endpoint,
    Map<String, dynamic> body, {
    bool retried = false,
  }) async {
    final response = await http
        .put(
          Uri.parse('$baseUrl$endpoint'),
          headers: await _getHeaders(),
          body: jsonEncode(body),
        )
        .timeout(const Duration(seconds: 20));

    if (response.statusCode == 401 &&
        !retried &&
        _shouldAttemptRefresh(endpoint)) {
      if (await tryRefreshToken()) {
        return put(endpoint, body, retried: true);
      }
    }

    return _handleResponse(response);
  }

  static dynamic _handleResponse(http.Response response) {
    final contentType = response.headers['content-type'] ?? '';
    dynamic data = {};

    if (contentType.contains('application/json') && response.body.isNotEmpty) {
      data = jsonDecode(response.body);
    }

    if (response.statusCode >= 200 && response.statusCode < 300) {
      return data;
    } else {
      final msg = data is Map ? (data['message'] ?? data['title']) : null;
      throw Exception(
          msg ?? 'Connection error occurred (${response.statusCode})');
    }
  }
}
