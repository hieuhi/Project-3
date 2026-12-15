class ContactInfo {
  final String address;
  final String phone;
  final String email;
  final String mapEmbedUrl;
  final String description;

  ContactInfo({
    required this.address,
    required this.phone,
    required this.email,
    required this.mapEmbedUrl,
    required this.description,
  });

  factory ContactInfo.fromJson(Map<String, dynamic> json) {
    return ContactInfo(
      address: (json['address'] ?? '').toString(),
      phone: (json['phone'] ?? '').toString(),
      email: (json['email'] ?? '').toString(),
      mapEmbedUrl: (json['mapEmbedUrl'] ?? '').toString(),
      description: (json['description'] ?? '').toString(),
    );
  }
}
