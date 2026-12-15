import '../services/api_service.dart';

class OtherLocation {
  final int id;
  final String name;
  final String slug;
  final String location;
  final String description;
  final String imageUrl;
  final bool isActive;

  OtherLocation({
    required this.id,
    required this.name,
    required this.slug,
    required this.location,
    required this.description,
    required this.imageUrl,
    required this.isActive,
  });

  factory OtherLocation.fromJson(Map<String, dynamic> json) {
    final images = json['images'] as List<dynamic>? ?? [];
    String rawImg = '';
    if (images.isNotEmpty) {
      final primary = images.firstWhere(
        (img) => img is Map && img['isPrimary'] == true,
        orElse: () => images[0],
      );
      if (primary is Map) {
        rawImg = (primary['imageUrl'] ?? '').toString();
      }
    }

    return OtherLocation(
      id: (json['id'] as num?)?.toInt() ?? 0,
      name: (json['name'] ?? '').toString(),
      slug: (json['slug'] ?? '').toString(),
      location: (json['location'] ?? '').toString(),
      description: (json['description'] ?? '').toString(),
      imageUrl: ApiService.resolveImageUrl(rawImg),
      isActive: json['isActive'] as bool? ?? true,
    );
  }
}
