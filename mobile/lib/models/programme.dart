class Programme {
  final int id;
  final String title;
  final String slug;
  final String description;
  final String imageUrl;
  final String location;
  final DateTime startDate;

  Programme({
    required this.id,
    required this.title,
    required this.slug,
    required this.description,
    required this.imageUrl,
    required this.location,
    required this.startDate,
  });

  factory Programme.fromJson(Map<String, dynamic> json) {
    String imgUrl = '';
    if (json['coverImageUrl'] != null && json['coverImageUrl'].toString().isNotEmpty) {
      imgUrl = 'http://10.0.2.2:5186${json['coverImageUrl']}';
    }

    return Programme(
      id: json['id'],
      title: json['title'],
      slug: json['slug'],
      description: json['shortDescription'] ?? '',
      imageUrl: imgUrl,
      location: json['location'] ?? 'Việt Nam',
      startDate: DateTime.parse(json['startDate']),
    );
  }
}