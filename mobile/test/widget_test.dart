
import 'package:flutter/material.dart';
import 'package:flutter_test/flutter_test.dart';
import 'package:mobile/main.dart';

void main() {
  testWidgets('Login screen displays correctly', (tester) async {
    // Test trực tiếp LoginScreen để không phụ thuộc vào
    // việc AuthGate đọc JWT từ bộ nhớ bảo mật.
    await tester.pumpWidget(
      const MaterialApp(
        home: LoginScreen(),
      ),
    );

    expect(find.text('EProject'), findsOneWidget);
    expect(find.text('Đăng nhập vào tài khoản của bạn'), findsOneWidget);
    expect(find.text('Tên đăng nhập'), findsOneWidget);
    expect(find.text('Mật khẩu'), findsOneWidget);
    expect(find.text('ĐĂNG NHẬP'), findsOneWidget);
  });
}
