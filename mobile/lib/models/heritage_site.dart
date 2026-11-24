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
    String imgUrl = '';
    if (json['primaryImageUrl'] != null && json['primaryImageUrl'].toString().isNotEmpty) {
      imgUrl = 'http://10.0.2.2:5186${json['primaryImageUrl']}';
    }

    return HeritageSite(
      id: json['id'],
      name: json['name'],
      slug: json['slug'],
      location: json['location'] ?? '',
      description: json['shortDescription'] ?? '',
      imageUrl: imgUrl,
      categoryName: json['categoryName'] ?? '',
    );
  }
}