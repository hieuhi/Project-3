import '../services/api_service.dart';

class GalleryItem {
  final int id;
  final String imageUrl;
  final String caption;
  final bool isActive;

  GalleryItem({
    required this.id,
    required this.imageUrl,
    required this.caption,
    required this.isActive,
  });

  factory GalleryItem.fromJson(Map<String, dynamic> json) {
    return GalleryItem(
      id: (json['id'] as num?)?.toInt() ?? 0,
      imageUrl: ApiService.resolveImageUrl(json['imageUrl']?.toString()),
      caption: (json['caption'] ?? '').toString(),
      isActive: json['isActive'] as bool? ?? true,
    );
  }
}
