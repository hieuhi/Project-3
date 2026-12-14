import 'package:flutter/material.dart';
import 'package:flutter_widget_from_html/flutter_widget_from_html.dart';
import '../services/api_service.dart';

class DetailScreen extends StatefulWidget {
  final String slug;
  const DetailScreen({super.key, required this.slug});
  @override
  State<DetailScreen> createState() => _DetailScreenState();
}

class _DetailScreenState extends State<DetailScreen> {
  Map<String, dynamic>? _data;
  bool _isLoading = true;

  @override
  void initState() {
    super.initState();
    _loadData();
  }

  Future<void> _loadData() async {
    try {
      final res = await ApiService.get('/api/heritage-sites/${widget.slug}');
      setState(() { _data = res; _isLoading = false; });
    } catch (e) {
      setState(() => _isLoading = false);
    }
  }

  @override
  Widget build(BuildContext context) {
    if (_isLoading) {
      return const Scaffold(
        backgroundColor: Color(0xFFF4EFE6),
        body: Center(child: CircularProgressIndicator()),
      );
    }

    if (_data == null) {
      return Scaffold(
        appBar: AppBar(backgroundColor: const Color(0xFF211C19), foregroundColor: Colors.white),
        body: const Center(child: Text('Data not found')),
      );
    }

    final images = _data!['images'] as List<dynamic>? ?? [];
    String? primaryImageUrl;
    if (images.isNotEmpty) {
      final primary = images.firstWhere((img) => img['isPrimary'] == true, orElse: () => images[0]);
      primaryImageUrl = 'http://10.0.2.2:5186${primary['imageUrl']}';
    } else if (_data!['primaryImageUrl'] != null) {
      primaryImageUrl = 'http://10.0.2.2:5186${_data!['primaryImageUrl']}';
    }

    return Scaffold(
      backgroundColor: const Color(0xFFF4EFE6),
      body: CustomScrollView(
        slivers: [
          // 1. Hero Image & AppBar
          SliverAppBar(
            expandedHeight: 300,
            pinned: true,
            backgroundColor: const Color(0xFF211C19),
            foregroundColor: Colors.white,
            flexibleSpace: FlexibleSpaceBar(
              title: Text(
                _data!['name'] ?? '',
                style: const TextStyle(fontSize: 16, fontWeight: FontWeight.bold),
              ),
              background: primaryImageUrl != null
                  ? Image.network(
                      primaryImageUrl,
                      fit: BoxFit.cover,
                      errorBuilder: (context, error, stackTrace) => Container(
                        color: Colors.grey[800],
                        child: const Icon(Icons.image_not_supported, color: Colors.white),
                      ),
                    )
                  : Container(color: const Color(0xFF211C19)),
            ),
          ),
          
          // 2. Detailed content
          SliverToBoxAdapter(
            child: Padding(
              padding: const EdgeInsets.all(20),
              child: Column(
                crossAxisAlignment: CrossAxisAlignment.start,
                children: [
                  // Category & Location
                  Row(
                    children: [
                      Container(
                        padding: const EdgeInsets.symmetric(horizontal: 8, vertical: 4),
                        decoration: BoxDecoration(
                          color: const Color(0xFF9B3C2D),
                          borderRadius: BorderRadius.circular(4),
                        ),
                        child: Text(
                          _data!['categoryName']?.toUpperCase() ?? 'HERITAGE',
                          style: const TextStyle(color: Colors.white, fontSize: 12, fontWeight: FontWeight.bold),
                        ),
                      ),
                      const SizedBox(width: 12),
                      const Icon(Icons.location_on, size: 16, color: Colors.grey),
                      const SizedBox(width: 4),
                      Expanded(
                        child: Text(
                          _data!['location'] ?? '',
                          style: const TextStyle(color: Colors.grey, fontSize: 14),
                          overflow: TextOverflow.ellipsis,
                        ),
                      ),
                    ],
                  ),
                  const SizedBox(height: 24),

                  // Short description
                  if (_data!['shortDescription'] != null && _data!['shortDescription'].toString().isNotEmpty) ...[
                    Text(
                      _data!['shortDescription'],
                      style: const TextStyle(fontSize: 16, fontStyle: FontStyle.italic, height: 1.5),
                    ),
                    const SizedBox(height: 24),
                  ],

                  // Historical background (HTML)
                  const Text('HISTORICAL BACKGROUND', style: TextStyle(color: Color(0xFF9B3C2D), fontWeight: FontWeight.bold, letterSpacing: 1.2)),
                  const SizedBox(height: 12),
                  HtmlWidget(
                    _data!['historicalBackground'] ?? '',
                    textStyle: const TextStyle(fontSize: 16, height: 1.6),
                  ),
                  
                  const SizedBox(height: 32),
                  const Divider(color: Color(0xFFCFC2AE)),
                  const SizedBox(height: 24),

                  // Architecture & Significance (HTML)
                  const Text('ARCHITECTURE & SIGNIFICANCE', style: TextStyle(color: Color(0xFF9B3C2D), fontWeight: FontWeight.bold, letterSpacing: 1.2)),
                  const SizedBox(height: 12),
                  HtmlWidget(
                    _data!['architectureAndSignificance'] ?? '',
                    textStyle: const TextStyle(fontSize: 16, height: 1.6),
                  ),

                  const SizedBox(height: 32),
                ],
              ),
            ),
          ),

          // 3. Photo gallery
          if (images.isNotEmpty)
            SliverToBoxAdapter(
              child: Container(
                color: const Color(0xFFDED3C3),
                padding: const EdgeInsets.symmetric(vertical: 24),
                child: Column(
                  crossAxisAlignment: CrossAxisAlignment.start,
                  children: [
                    const Padding(
                      padding: EdgeInsets.symmetric(horizontal: 20),
                      child: Text('PHOTO GALLERY', style: TextStyle(color: Color(0xFF9B3C2D), fontWeight: FontWeight.bold, letterSpacing: 1.2)),
                    ),
                    const SizedBox(height: 16),
                    SizedBox(
                      height: 120,
                      child: ListView.builder(
                        scrollDirection: Axis.horizontal,
                        padding: const EdgeInsets.symmetric(horizontal: 20),
                        itemCount: images.length,
                        itemBuilder: (context, index) {
                          final imgUrl = 'http://10.0.2.2:5186${images[index]['imageUrl']}';
                          return Padding(
                            padding: const EdgeInsets.only(right: 12),
                            child: ClipRRect(
                              borderRadius: BorderRadius.circular(8),
                              child: Image.network(
                                imgUrl,
                                width: 160,
                                height: 120,
                                fit: BoxFit.cover,
                                errorBuilder: (context, error, stackTrace) => Container(
                                  width: 160,
                                  color: Colors.grey[400],
                                  child: const Icon(Icons.image_not_supported, color: Colors.white),
                                ),
                              ),
                            ),
                          );
                        },
                      ),
                    ),
                  ],
                ),
              ),
            ),
          
          // Bottom spacing
          const SliverToBoxAdapter(child: SizedBox(height: 40)),
        ],
      ),
    );
  }
}