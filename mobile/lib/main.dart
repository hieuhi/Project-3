import 'package:flutter/material.dart';
import 'package:google_fonts/google_fonts.dart';
import 'package:provider/provider.dart';
import 'providers/auth_provider.dart';
import 'screens/main_navigator.dart';

void main() {
  runApp(const MyApp());
}

class MyApp extends StatelessWidget {
  const MyApp({super.key});

  @override
  Widget build(BuildContext context) {
    final baseTextTheme = ThemeData.light().textTheme;
    return ChangeNotifierProvider(
      create: (_) => AuthProvider(),
      child: MaterialApp(
        title: 'HeritageTrail',
        debugShowCheckedModeBanner: false,
        theme: ThemeData(
          colorScheme: ColorScheme.fromSeed(
            seedColor: const Color(0xFF9B3C2D),
            primary: const Color(0xFF9B3C2D),
          ),
          useMaterial3: true,
          scaffoldBackgroundColor: const Color(0xFFFAF8F4),
          textTheme: GoogleFonts.dmSansTextTheme(baseTextTheme),
        ),
        home: const MainNavigator(),
      ),
    );
  }
}
