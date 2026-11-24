import 'package:flutter/material.dart';
import 'package:provider/provider.dart';
import '../providers/auth_provider.dart';
import 'login_screen.dart';

class ProfileScreen extends StatelessWidget {
  const ProfileScreen({super.key});

  @override
  Widget build(BuildContext context) {
    final auth = context.watch<AuthProvider>();

    if (!auth.isAuthenticated) {
      return Center(
        child: Column(
          mainAxisAlignment: MainAxisAlignment.center,
          children: [
            const Text('Bạn chưa đăng nhập', style: TextStyle(fontSize: 18)),
            const SizedBox(height: 16),
            ElevatedButton(
              onPressed: () => Navigator.push(context, MaterialPageRoute(builder: (_) => const LoginScreen())),
              child: const Text('Đi đến Đăng nhập'),
            )
          ],
        ),
      );
    }

    final user = auth.user!;
    return SingleChildScrollView(
      padding: const EdgeInsets.all(24),
      child: Column(
        children: [
          const SizedBox(height: 20),
          CircleAvatar(
            radius: 50,
            backgroundColor: const Color(0xFF211C19),
            child: Text(
              (user['username'] ?? 'U')[0].toUpperCase(),
              style: const TextStyle(fontSize: 40, color: Color(0xFFE8BD76), fontWeight: FontWeight.bold),
            ),
          ),
          const SizedBox(height: 16),
          Text(user['username'] ?? 'Người dùng', style: const TextStyle(fontSize: 24, fontWeight: FontWeight.bold, fontFamily: 'serif')),
          Text(user['email'] ?? '', style: TextStyle(color: Colors.grey[600])),
          const SizedBox(height: 32),
          Card(
            shape: RoundedRectangleBorder(borderRadius: BorderRadius.circular(12)),
            child: Column(
              children: [
                ListTile(
                  leading: const Icon(Icons.badge, color: Color(0xFF9B3C2D)),
                  title: const Text('Vai trò'),
                  trailing: Text(user['role'] == 'Admin' ? 'Quản trị viên' : 'Thành viên', style: const TextStyle(fontWeight: FontWeight.bold)),
                ),
                const Divider(height: 1),
                ListTile(
                  leading: const Icon(Icons.email, color: Color(0xFF9B3C2D)),
                  title: const Text('Email'),
                  subtitle: Text(user['email'] ?? ''),
                ),
              ],
            ),
          ),
          const SizedBox(height: 32),
          SizedBox(
            width: double.infinity,
            height: 50,
            child: OutlinedButton.icon(
              onPressed: () => context.read<AuthProvider>().logout(),
              icon: const Icon(Icons.logout, color: Colors.red),
              label: const Text('ĐĂNG XUẤT', style: TextStyle(color: Colors.red)),
              style: OutlinedButton.styleFrom(side: const BorderSide(color: Colors.red)),
            ),
          )
        ],
      ),
    );
  }
}