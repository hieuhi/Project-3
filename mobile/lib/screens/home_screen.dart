import 'package:flutter/material.dart';
import 'package:provider/provider.dart';
import '../models/heritage_site.dart';
import '../services/api_service.dart';
import '../providers/auth_provider.dart';
import 'detail_screen.dart';
import 'login_screen.dart';

class HomeScreen extends StatefulWidget {
  const HomeScreen({super.key});
  @override
  State<HomeScreen> createState() => _HomeScreenState();
}

class _HomeScreenState extends State<HomeScreen> {
  List<HeritageSite> _sites = [];
  bool _isLoading = true;

  @override
  void initState() {
    super.initState();
    _loadSites();
  }

  Future<void> _loadSites() async {
    try {
      final res = await ApiService.get('/api/heritage-sites?pageSize=20');
      final items = res['items'] as List;
      setState(() {
        _sites = items.map((e) => HeritageSite.fromJson(e)).toList();
        _isLoading = false;
      });
    } catch (e) {
      setState(() => _isLoading = false);
    }
  }

  @override
  Widget build(BuildContext context) {
    final auth = context.watch<AuthProvider>();
    
    return Scaffold(
      backgroundColor: const Color(0xFFF4EFE6),
      appBar: AppBar(
        backgroundColor: const Color(0xFF211C19),
        foregroundColor: Colors.white,
        title: const Text('HeritageTrail'),
        actions: [
          if (auth.isAuthenticated)
            IconButton(
              icon: const Icon(Icons.logout),
              onPressed: () => context.read<AuthProvider>().logout(),
            )
          else
            IconButton(
              icon: const Icon(Icons.login),
              onPressed: () => Navigator.push(context, MaterialPageRoute(builder: (_) => const LoginScreen())),
            )
        ],
      ),
      body: _isLoading 
        ? const Center(child: CircularProgressIndicator())
        : ListView.builder(
            padding: const EdgeInsets.all(16),
            itemCount: _sites.length,
            itemBuilder: (context, index) {
              final site = _sites[index];
              return Card(
                margin: const EdgeInsets.only(bottom: 16),
                clipBehavior: Clip.antiAlias,
                shape: RoundedRectangleBorder(borderRadius: BorderRadius.circular(12)),
                child: InkWell(
                  onTap: () => Navigator.push(context, MaterialPageRoute(builder: (_) => DetailScreen(slug: site.slug))),
                  child: Column(
                    crossAxisAlignment: CrossAxisAlignment.start,
                    children: [
                      // Safe image display handling
                      if (site.imageUrl.isNotEmpty)
                        Image.network(
                          site.imageUrl, 
                          height: 200, 
                          width: double.infinity, 
                          fit: BoxFit.cover,
                          errorBuilder: (context, error, stackTrace) {
                            return Container(
                              height: 200,
                              width: double.infinity,
                              color: Colors.grey[300],
                              child: const Icon(Icons.image_not_supported, size: 50, color: Colors.grey),
                            );
                          },
                        )
                      else
                        Container(
                          height: 200,
                          width: double.infinity,
                          color: Colors.grey[300],
                          child: const Icon(Icons.image_not_supported, size: 50, color: Colors.grey),
                        ),
                      
                      Padding(
                        padding: const EdgeInsets.all(16),
                        child: Column(
                          crossAxisAlignment: CrossAxisAlignment.start,
                          children: [
                            Text(site.categoryName.toUpperCase(), style: const TextStyle(color: Color(0xFF9B3C2D), fontSize: 12, fontWeight: FontWeight.bold)),
                            const SizedBox(height: 8),
                            Text(site.name, style: const TextStyle(fontSize: 20, fontFamily: 'serif', fontWeight: FontWeight.bold)),
                            const SizedBox(height: 4),
                            Text(site.location, style: TextStyle(color: Colors.grey[600])),
                          ],
                        ),
                      )
                    ],
                  ),
                ),
              );
            },
          ),
    );
  }
}