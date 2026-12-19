import 'package:flutter/material.dart';
import 'package:flutter_test/flutter_test.dart';
import 'package:provider/provider.dart';
import 'package:mobile/main.dart';
import 'package:mobile/models/about_us_section.dart';
import 'package:mobile/models/contact_info.dart';
import 'package:mobile/models/gallery_item.dart';
import 'package:mobile/models/heritage_site.dart';
import 'package:mobile/models/programme.dart';
import 'package:mobile/providers/auth_provider.dart';
import 'package:mobile/screens/change_password_screen.dart';
import 'package:mobile/screens/contact_us_screen.dart';
import 'package:mobile/screens/forgot_password_screen.dart';
import 'package:mobile/screens/login_screen.dart';
import 'package:mobile/screens/register_screen.dart';
import 'package:mobile/services/api_service.dart';

void main() {
  group('ApiService.resolveImageUrl', () {
    test('returns empty string for null or blank input', () {
      expect(ApiService.resolveImageUrl(null), '');
      expect(ApiService.resolveImageUrl('   '), '');
    });

    test('preserves absolute http/https URLs', () {
      expect(
        ApiService.resolveImageUrl('https://cdn.example.com/a.jpg'),
        'https://cdn.example.com/a.jpg',
      );
      expect(
        ApiService.resolveImageUrl('http://localhost:5186/uploads/a.jpg'),
        'http://localhost:5186/uploads/a.jpg',
      );
    });

    test('prepends baseUrl for relative paths', () {
      expect(
        ApiService.resolveImageUrl('/uploads/test.jpg'),
        '${ApiService.baseUrl}/uploads/test.jpg',
      );
      expect(
        ApiService.resolveImageUrl('uploads/test.jpg'),
        '${ApiService.baseUrl}/uploads/test.jpg',
      );
    });
  });

  group('Model parsing', () {
    test('HeritageSite.fromJson parses fields and resolves image', () {
      final site = HeritageSite.fromJson({
        'id': 1,
        'name': 'Hoi An',
        'slug': 'hoi-an',
        'location': 'Quang Nam',
        'shortDescription': 'Ancient town',
        'primaryImageUrl': '/uploads/hoian.jpg',
        'categoryName': 'Monuments',
      });
      expect(site.id, 1);
      expect(site.name, 'Hoi An');
      expect(site.imageUrl, '${ApiService.baseUrl}/uploads/hoian.jpg');
    });

    test('Programme.fromJson parses optional age and capacity', () {
      final prog = Programme.fromJson({
        'id': 5,
        'title': 'Heritage Walk',
        'slug': 'heritage-walk',
        'shortDescription': 'Guided walk',
        'coverImageUrl': 'https://example.com/walk.jpg',
        'location': 'Hanoi',
        'startDate': DateTime.now().add(const Duration(days: 5)).toIso8601String(),
        'minAge': 18,
        'isFree': true,
        'maxParticipants': 30,
      });
      expect(prog.minAge, 18);
      expect(prog.isFree, true);
      expect(prog.maxParticipants, 30);
      expect(prog.isPast, false);
    });

    test('GalleryItem, AboutUsSection, and ContactInfo parse cleanly', () {
      final gallery = GalleryItem.fromJson({
        'id': 2,
        'imageUrl': '/uploads/g1.jpg',
        'caption': 'Old Quarter',
        'isActive': true,
      });
      expect(gallery.imageUrl, '${ApiService.baseUrl}/uploads/g1.jpg');

      final about = AboutUsSection.fromJson({
        'id': 3,
        'key': 'our-mission',
        'title': 'Our Mission',
        'bodyHtml': '<p>Preserve heritage</p>',
        'displayOrder': 2,
      });
      expect(about.title, 'Our Mission');

      final contact = ContactInfo.fromJson({
        'address': '13 Phan Tay Nhac',
        'email': 'contact@heritagetrail.org',
        'phone': '0123456789',
      });
      expect(contact.address, '13 Phan Tay Nhac');
    });
  });

  group('Widget smoke tests', () {
    testWidgets('MyApp renders 4 bottom navigation tabs', (tester) async {
      await tester.pumpWidget(const MyApp());
      expect(find.text('Explore'), findsOneWidget);
      expect(find.text('Events'), findsOneWidget);
      expect(find.text('Gallery'), findsOneWidget);
      expect(find.text('Account'), findsOneWidget);
    });

    testWidgets('LoginScreen renders fields and button', (tester) async {
      await tester.pumpWidget(
        ChangeNotifierProvider(
          create: (_) => AuthProvider(),
          child: const MaterialApp(home: LoginScreen()),
        ),
      );
      expect(find.text('Username'), findsOneWidget);
      expect(find.text('Password'), findsOneWidget);
      expect(find.text('SIGN IN'), findsOneWidget);
    });

    testWidgets('RegisterScreen renders Date of Birth and Confirm Password',
        (tester) async {
      await tester.pumpWidget(
        const MaterialApp(home: RegisterScreen()),
      );
      expect(find.text('Date of Birth (Optional)'), findsOneWidget);
      expect(find.text('Confirm Password'), findsOneWidget);
      expect(find.text('SIGN UP'), findsOneWidget);
    });

    testWidgets('ContactUsScreen renders topic dropdown and 0/500 counter',
        (tester) async {
      await tester.pumpWidget(
        ChangeNotifierProvider(
          create: (_) => AuthProvider(),
          child: const MaterialApp(home: ContactUsScreen()),
        ),
      );
      expect(find.text('Heritage Site Information'), findsOneWidget);
      expect(find.text('0/500'), findsOneWidget);
      expect(find.text('SEND QUESTION'), findsOneWidget);
    });

    testWidgets('ForgotPasswordScreen validates invalid email', (tester) async {
      await tester.pumpWidget(
        const MaterialApp(home: ForgotPasswordScreen()),
      );
      expect(find.text('Forgot Password'), findsOneWidget);
      await tester.enterText(find.byType(TextField), 'invalid-email');
      await tester.tap(find.text('SEND RESET LINK'));
      await tester.pump();
      expect(find.text('Please enter a valid email address.'), findsOneWidget);
    });

    testWidgets('ChangePasswordScreen validates weak new password', (tester) async {
      await tester.pumpWidget(
        ChangeNotifierProvider(
          create: (_) => AuthProvider(),
          child: const MaterialApp(home: ChangePasswordScreen()),
        ),
      );
      final fields = find.byType(TextField);
      await tester.enterText(fields.at(0), 'OldPass123');
      await tester.enterText(fields.at(1), 'weak');
      await tester.enterText(fields.at(2), 'weak');
      await tester.tap(find.text('UPDATE PASSWORD'));
      await tester.pump();
      expect(
        find.text(
            'New password must be 8–100 characters with at least one letter and one number.'),
        findsOneWidget,
      );
    });

    testWidgets('RegisterScreen rejects weak password before submit',
        (tester) async {
      await tester.pumpWidget(
        const MaterialApp(home: RegisterScreen()),
      );
      final fields = find.byType(TextField);
      await tester.enterText(fields.at(3), '12345');
      await tester.enterText(fields.at(4), '12345');
      await tester.ensureVisible(find.text('SIGN UP'));
      await tester.tap(find.text('SIGN UP'));
      await tester.pump();
      expect(
        find.text(
            'Password must be 8–100 characters with at least one letter and one number.'),
        findsOneWidget,
      );
    });
  });
}
