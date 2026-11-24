import 'dart:convert';
import 'package:flutter_secure_storage/flutter_secure_storage.dart';
import 'package:http/http.dart' as http;

class ApiService {
  // Lưu ý: 10.0.2.2 là địa chỉ IP của máy tính host khi chạy trên Android Emulator
  static const String baseUrl = 'http://10.0.2.2:5186';
  static const storage = FlutterSecureStorage();

  static Future<Map<String, String>> _getHeaders() async {
    final token = await storage.read(key: 'eproject_token');
    final headers = {'Content-Type': 'application/json', 'Accept': 'application/json'};
    if (token != null) {
      headers['Authorization'] = 'Bearer $token';
    }
    return headers;
  }

  static Future<dynamic> get(String endpoint) async {
    final response = await http.get(
      Uri.parse('$baseUrl$endpoint'),
      headers: await _getHeaders(),
    ).timeout(const Duration(seconds: 20));

    return _handleResponse(response);
  }

  static Future<dynamic> post(String endpoint, Map<String, dynamic> body) async {
    final response = await http.post(
      Uri.parse('$baseUrl$endpoint'),
      headers: await _getHeaders(),
      body: jsonEncode(body),
    ).timeout(const Duration(seconds: 20));

    return _handleResponse(response);
  }

  static dynamic _handleResponse(http.Response response) {
    final contentType = response.headers['content-type'] ?? '';
    dynamic data = {};
    
    if (contentType.contains('application/json')) {
      data = jsonDecode(response.body);
    }

    if (response.statusCode >= 200 && response.statusCode < 300) {
      return data;
    } else {
      throw Exception(data['message'] ?? 'Đã xảy ra lỗi kết nối (${response.statusCode})');
    }
  }
}