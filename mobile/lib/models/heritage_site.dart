import '../services/api_service.dart';

class HeritageSite {
  final int id;
  final String name;
  final String slug;
  final String location;
  final String description;
  final String imageUrl;
  final String categoryName;

  HeritageSite({
    required this.id,
    required this.name,
    required this.slug,
    required this.location,
    required this.description,
    required this.imageUrl,
    required this.categoryName,
  });

  factory HeritageSite.fromJson(Map<String, dynamic> json) {
    return HeritageSite(
      id: (json['id'] as num?)?.toInt() ?? 0,
      name: (json['name'] ?? '').toString(),
      slug: (json['slug'] ?? '').toString(),
      location: (json['location'] ?? '').toString(),
      description: (json['shortDescription'] ?? '').toString(),
      imageUrl: ApiService.resolveImageUrl(json['primaryImageUrl']?.toString()),
      categoryName: (json['categoryName'] ?? '').toString(),
    );
  }
}
