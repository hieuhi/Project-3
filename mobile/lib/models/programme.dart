import '../services/api_service.dart';

class Programme {
  final int id;
  final String title;
  final String slug;
  final String description;
  final String imageUrl;
  final String location;
  final DateTime startDate;
  final DateTime? endDate;
  final int? minAge;
  final bool isFree;
  final int? maxParticipants;

  Programme({
    required this.id,
    required this.title,
    required this.slug,
    required this.description,
    required this.imageUrl,
    required this.location,
    required this.startDate,
    this.endDate,
    this.minAge,
    this.isFree = true,
    this.maxParticipants,
  });

  bool get isPast => startDate.isBefore(DateTime.now());

  factory Programme.fromJson(Map<String, dynamic> json) {
    return Programme(
      id: (json['id'] as num?)?.toInt() ?? 0,
      title: (json['title'] ?? '').toString(),
      slug: (json['slug'] ?? '').toString(),
      description: (json['shortDescription'] ?? '').toString(),
      imageUrl: ApiService.resolveImageUrl(json['coverImageUrl']?.toString()),
      location: (json['location'] ?? 'Vietnam').toString(),
      startDate: DateTime.tryParse((json['startDate'] ?? '').toString()) ??
          DateTime.now(),
      endDate: json['endDate'] != null
          ? DateTime.tryParse(json['endDate'].toString())
          : null,
      minAge: (json['minAge'] as num?)?.toInt(),
      isFree: json['isFree'] as bool? ?? true,
      maxParticipants: (json['maxParticipants'] as num?)?.toInt(),
    );
  }
}
