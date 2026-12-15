class AboutUsSection {
  final int id;
  final String key;
  final String title;
  final String bodyHtml;
  final int displayOrder;

  AboutUsSection({
    required this.id,
    required this.key,
    required this.title,
    required this.bodyHtml,
    required this.displayOrder,
  });

  factory AboutUsSection.fromJson(Map<String, dynamic> json) {
    return AboutUsSection(
      id: (json['id'] as num?)?.toInt() ?? 0,
      key: (json['key'] ?? '').toString(),
      title: (json['title'] ?? '').toString(),
      bodyHtml: (json['bodyHtml'] ?? '').toString(),
      displayOrder: (json['displayOrder'] as num?)?.toInt() ?? 0,
    );
  }
}
