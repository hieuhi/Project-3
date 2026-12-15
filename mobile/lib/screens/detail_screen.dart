import 'package:flutter/material.dart';
import 'package:flutter_widget_from_html/flutter_widget_from_html.dart';
import 'package:google_fonts/google_fonts.dart';
import 'package:provider/provider.dart';
import '../providers/auth_provider.dart';
import '../services/api_service.dart';
import '../widgets/fade_toast.dart';
import 'login_screen.dart';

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
      if (mounted) {
        setState(() {
          _data = res;
          _isLoading = false;
        });
      }
    } catch (_) {
      if (mounted) setState(() => _isLoading = false);
    }
  }

  void _openFullScreenImage(String imageUrl) {
    showDialog(
      context: context,
      builder: (_) => Dialog(
        backgroundColor: Colors.black,
        insetPadding: EdgeInsets.zero,
        child: Stack(
          children: [
            Center(
              child: InteractiveViewer(
                child: Image.network(imageUrl, fit: BoxFit.contain),
              ),
            ),
            Positioned(
              top: 32,
              right: 16,
              child: IconButton(
                icon: const Icon(Icons.close, color: Colors.white, size: 28),
                onPressed: () => Navigator.pop(context),
              ),
            ),
          ],
        ),
      ),
    );
  }

  void _openAskQuestionSheet() {
    final auth = context.read<AuthProvider>();
    if (!auth.isAuthenticated) {
      Navigator.push(
        context,
        MaterialPageRoute(builder: (_) => const LoginScreen()),
      );
      return;
    }

    final siteName = (_data?['name'] ?? 'Heritage Site').toString();
    final controller = TextEditingController();
    bool isSending = false;
    String? errorMsg;

    showModalBottomSheet(
      context: context,
      isScrollControlled: true,
      backgroundColor: Colors.white,
      shape: const RoundedRectangleBorder(
        borderRadius: BorderRadius.vertical(top: Radius.circular(28)),
      ),
      builder: (sheetCtx) => StatefulBuilder(
        builder: (ctx, setSheetState) => Padding(
          padding: EdgeInsets.only(
            left: 22,
            right: 22,
            top: 14,
            bottom: MediaQuery.of(ctx).viewInsets.bottom + 24,
          ),
          child: Column(
            mainAxisSize: MainAxisSize.min,
            crossAxisAlignment: CrossAxisAlignment.start,
            children: [
              sheetDragHandle(),
              Text(
                'Ask about $siteName',
                style: GoogleFonts.playfairDisplay(
                  fontSize: 22,
                  fontWeight: FontWeight.bold,
                  color: const Color(0xFF1E1916),
                ),
              ),
              const SizedBox(height: 16),
              if (errorMsg != null) ...[
                Container(
                  width: double.infinity,
                  padding: const EdgeInsets.all(12),
                  decoration: BoxDecoration(
                    color: Colors.red[50],
                    borderRadius: BorderRadius.circular(12),
                  ),
                  child: Text(errorMsg!,
                      style: const TextStyle(color: Colors.red)),
                ),
                const SizedBox(height: 12),
              ],
              TextField(
                controller: controller,
                maxLines: 4,
                maxLength: 500,
                decoration: sheetInputDecoration(
                  'Your Question (10–500 characters)',
                  hint: 'Ask something about $siteName...',
                ),
              ),
              const SizedBox(height: 14),
              SizedBox(
                width: double.infinity,
                height: 50,
                child: ElevatedButton(
                  style: ElevatedButton.styleFrom(
                    backgroundColor: const Color(0xFF9B3C2D),
                    shape: const StadiumBorder(),
                  ),
                  onPressed: isSending
                      ? null
                      : () async {
                          final text = controller.text.trim();
                          if (text.length < 10) {
                            setSheetState(() => errorMsg =
                                'Question must be at least 10 characters.');
                            return;
                          }
                          setSheetState(() {
                            isSending = true;
                            errorMsg = null;
                          });
                          try {
                            await ApiService.post('/api/queries', {
                              'subject': 'Heritage Site Information',
                              'message': '[$siteName] $text',
                            });
                            if (ctx.mounted) Navigator.pop(ctx);
                            if (mounted) {
                              showFadeToast(
                                context,
                                'Question sent! We will respond shortly.',
                              );
                            }
                          } catch (e) {
                            setSheetState(() {
                              isSending = false;
                              errorMsg =
                                  e.toString().replaceFirst('Exception: ', '');
                            });
                          }
                        },
                  child: isSending
                      ? const SizedBox(
                          height: 20,
                          width: 20,
                          child: CircularProgressIndicator(
                            color: Colors.white,
                            strokeWidth: 2,
                          ),
                        )
                      : const Text(
                          'SEND QUESTION',
                          style: TextStyle(
                            color: Colors.white,
                            fontWeight: FontWeight.bold,
                          ),
                        ),
                ),
              ),
            ],
          ),
        ),
      ),
    );
  }

  void _openInviteFriendSheet() {
    final auth = context.read<AuthProvider>();
    if (!auth.isAuthenticated) {
      Navigator.push(
        context,
        MaterialPageRoute(builder: (_) => const LoginScreen()),
      );
      return;
    }

    final siteId = (_data?['id'] as num?)?.toInt();
    final siteName = (_data?['name'] ?? 'this heritage site').toString();
    final emailController = TextEditingController();
    final nameController = TextEditingController();
    final messageController = TextEditingController();
    bool isSending = false;
    String? errorMsg;

    showModalBottomSheet(
      context: context,
      isScrollControlled: true,
      backgroundColor: Colors.white,
      shape: const RoundedRectangleBorder(
        borderRadius: BorderRadius.vertical(top: Radius.circular(28)),
      ),
      builder: (sheetCtx) => StatefulBuilder(
        builder: (ctx, setSheetState) => Padding(
          padding: EdgeInsets.only(
            left: 22,
            right: 22,
            top: 14,
            bottom: MediaQuery.of(ctx).viewInsets.bottom + 24,
          ),
          child: Column(
            mainAxisSize: MainAxisSize.min,
            crossAxisAlignment: CrossAxisAlignment.start,
            children: [
              sheetDragHandle(),
              Text(
                'Invite Friends to $siteName',
                style: GoogleFonts.playfairDisplay(
                  fontSize: 22,
                  fontWeight: FontWeight.bold,
                  color: const Color(0xFF1E1916),
                ),
              ),
              const SizedBox(height: 16),
              if (errorMsg != null) ...[
                Container(
                  width: double.infinity,
                  padding: const EdgeInsets.all(12),
                  decoration: BoxDecoration(
                    color: Colors.red[50],
                    borderRadius: BorderRadius.circular(12),
                  ),
                  child: Text(errorMsg!,
                      style: const TextStyle(color: Colors.red)),
                ),
                const SizedBox(height: 12),
              ],
              TextField(
                controller: emailController,
                keyboardType: TextInputType.emailAddress,
                decoration: sheetInputDecoration(
                  'Recipient Email *',
                  icon: Icons.email_outlined,
                ),
              ),
              const SizedBox(height: 12),
              TextField(
                controller: nameController,
                decoration: sheetInputDecoration(
                  'Recipient Name (Optional)',
                  icon: Icons.person_outline_rounded,
                ),
              ),
              const SizedBox(height: 12),
              TextField(
                controller: messageController,
                maxLines: 2,
                decoration: sheetInputDecoration(
                  'Personal Message (Optional)',
                  icon: Icons.chat_bubble_outline_rounded,
                ),
              ),
              const SizedBox(height: 18),
              SizedBox(
                width: double.infinity,
                height: 50,
                child: ElevatedButton(
                  style: ElevatedButton.styleFrom(
                    backgroundColor: const Color(0xFF9B3C2D),
                    shape: const StadiumBorder(),
                  ),
                  onPressed: isSending
                      ? null
                      : () async {
                          final email = emailController.text.trim();
                          if (email.isEmpty || !email.contains('@')) {
                            setSheetState(
                                () => errorMsg = 'Please enter a valid email.');
                            return;
                          }
                          setSheetState(() {
                            isSending = true;
                            errorMsg = null;
                          });
                          try {
                            await ApiService.post('/api/email-invitations', {
                              'heritageSiteId': siteId,
                              'recipientEmail': email,
                              'recipientName': nameController.text.trim(),
                              'personalMessage': messageController.text.trim(),
                            });
                            if (ctx.mounted) Navigator.pop(ctx);
                            if (mounted) {
                              showFadeToast(context, 'Invitation sent!');
                            }
                          } catch (e) {
                            setSheetState(() {
                              isSending = false;
                              errorMsg =
                                  e.toString().replaceFirst('Exception: ', '');
                            });
                          }
                        },
                  child: isSending
                      ? const SizedBox(
                          height: 20,
                          width: 20,
                          child: CircularProgressIndicator(
                            color: Colors.white,
                            strokeWidth: 2,
                          ),
                        )
                      : const Text(
                          'SEND INVITATION',
                          style: TextStyle(
                            color: Colors.white,
                            fontWeight: FontWeight.bold,
                          ),
                        ),
                ),
              ),
            ],
          ),
        ),
      ),
    );
  }

  @override
  Widget build(BuildContext context) {
    if (_isLoading) {
      return const Scaffold(
        backgroundColor: Color(0xFFFAF8F4),
        body: Center(child: CircularProgressIndicator()),
      );
    }

    if (_data == null) {
      return Scaffold(
        backgroundColor: const Color(0xFFFAF8F4),
        appBar: AppBar(
          backgroundColor: const Color(0xFF211C19),
          foregroundColor: Colors.white,
        ),
        body: const Center(child: Text('Data not found')),
      );
    }

    final images = _data!['images'] as List<dynamic>? ?? [];
    String primaryImageUrl = '';
    if (images.isNotEmpty) {
      final primary = images.firstWhere(
        (img) => img['isPrimary'] == true,
        orElse: () => images[0],
      );
      primaryImageUrl =
          ApiService.resolveImageUrl(primary['imageUrl']?.toString());
    } else if (_data!['primaryImageUrl'] != null) {
      primaryImageUrl =
          ApiService.resolveImageUrl(_data!['primaryImageUrl']?.toString());
    }

    final categoryName = (_data!['categoryName'] ?? 'Heritage').toString();
    final location = (_data!['location'] ?? '').toString();

    return Scaffold(
      backgroundColor: Colors.white,
      body: CustomScrollView(
        slivers: [
          SliverToBoxAdapter(
            child: Stack(
              children: [
                SizedBox(
                  height: 340,
                  width: double.infinity,
                  child: primaryImageUrl.isNotEmpty
                      ? Image.network(
                          primaryImageUrl,
                          fit: BoxFit.cover,
                          errorBuilder: (_, __, ___) => Container(
                            color: const Color(0xFF2E2622),
                            child: const Icon(Icons.image_not_supported,
                                color: Colors.white54, size: 48),
                          ),
                        )
                      : Container(color: const Color(0xFF211C19)),
                ),
                Positioned(
                  top: 0,
                  left: 16,
                  right: 16,
                  child: SafeArea(
                    child: Padding(
                      padding: const EdgeInsets.only(top: 8),
                      child: Row(
                        mainAxisAlignment: MainAxisAlignment.spaceBetween,
                        children: [
                          _circleOverlayButton(
                            icon: Icons.arrow_back_ios_new_rounded,
                            onPressed: () => Navigator.pop(context),
                          ),
                          _circleOverlayButton(
                            icon: Icons.share_outlined,
                            onPressed: _openInviteFriendSheet,
                          ),
                        ],
                      ),
                    ),
                  ),
                ),
                Positioned(
                  left: 0,
                  right: 0,
                  bottom: 0,
                  child: Container(
                    height: 28,
                    decoration: const BoxDecoration(
                      color: Colors.white,
                      borderRadius: BorderRadius.vertical(
                        top: Radius.circular(28),
                      ),
                    ),
                  ),
                ),
              ],
            ),
          ),
          SliverToBoxAdapter(
            child: Container(
              color: Colors.white,
              padding: const EdgeInsets.fromLTRB(22, 0, 22, 32),
              child: Column(
                crossAxisAlignment: CrossAxisAlignment.start,
                children: [
                  Row(
                    crossAxisAlignment: CrossAxisAlignment.start,
                    children: [
                      Expanded(
                        child: Text(
                          (_data!['name'] ?? '').toString(),
                          style: GoogleFonts.playfairDisplay(
                            fontSize: 28,
                            fontWeight: FontWeight.bold,
                            color: const Color(0xFF1E1916),
                            height: 1.18,
                          ),
                        ),
                      ),
                      const SizedBox(width: 12),
                      Container(
                        padding: const EdgeInsets.symmetric(
                            horizontal: 10, vertical: 6),
                        decoration: BoxDecoration(
                          color: const Color(0xFF9B3C2D).withValues(alpha: 0.1),
                          borderRadius: BorderRadius.circular(16),
                        ),
                        child: Text(
                          categoryName,
                          style: const TextStyle(
                            color: Color(0xFF9B3C2D),
                            fontSize: 12,
                            fontWeight: FontWeight.w700,
                          ),
                        ),
                      ),
                    ],
                  ),
                  const SizedBox(height: 8),
                  Row(
                    children: [
                      const Icon(Icons.location_on_outlined,
                          size: 16, color: Color(0xFF6F655B)),
                      const SizedBox(width: 4),
                      Expanded(
                        child: Text(
                          location,
                          style: const TextStyle(
                            color: Color(0xFF6F655B),
                            fontSize: 14,
                          ),
                        ),
                      ),
                    ],
                  ),
                  const SizedBox(height: 20),
                  Container(
                    padding: const EdgeInsets.symmetric(vertical: 14),
                    decoration: const BoxDecoration(
                      border: Border.symmetric(
                        horizontal: BorderSide(color: Color(0xFFEDE6DA)),
                      ),
                    ),
                    child: Row(
                      children: [
                        _quickInfoCell(
                          Icons.account_balance_outlined,
                          categoryName,
                        ),
                        _verticalDivider(),
                        _quickInfoCell(
                          Icons.photo_library_outlined,
                          '${images.length} Photos',
                        ),
                        _verticalDivider(),
                        _quickInfoCell(
                          Icons.mail_outline_rounded,
                          'Invite Ready',
                        ),
                      ],
                    ),
                  ),
                  const SizedBox(height: 20),
                  if (_data!['shortDescription'] != null &&
                      _data!['shortDescription'].toString().isNotEmpty) ...[
                    Text(
                      _data!['shortDescription'],
                      style: const TextStyle(
                        fontSize: 15,
                        height: 1.6,
                        color: Color(0xFF3A3029),
                      ),
                    ),
                    const SizedBox(height: 24),
                  ],
                  Text(
                    'Historical Background',
                    style: GoogleFonts.playfairDisplay(
                      fontSize: 20,
                      fontWeight: FontWeight.bold,
                      color: const Color(0xFF1E1916),
                    ),
                  ),
                  const SizedBox(height: 10),
                  HtmlWidget(
                    _data!['historicalBackground'] ?? '',
                    textStyle: const TextStyle(
                      fontSize: 15,
                      height: 1.6,
                      color: Color(0xFF4B423B),
                    ),
                  ),
                  const SizedBox(height: 24),
                  Text(
                    'Architecture & Significance',
                    style: GoogleFonts.playfairDisplay(
                      fontSize: 20,
                      fontWeight: FontWeight.bold,
                      color: const Color(0xFF1E1916),
                    ),
                  ),
                  const SizedBox(height: 10),
                  HtmlWidget(
                    _data!['architectureAndSignificance'] ?? '',
                    textStyle: const TextStyle(
                      fontSize: 15,
                      height: 1.6,
                      color: Color(0xFF4B423B),
                    ),
                  ),
                  if (images.isNotEmpty) ...[
                    const SizedBox(height: 28),
                    Text(
                      'Highlights',
                      style: GoogleFonts.playfairDisplay(
                        fontSize: 20,
                        fontWeight: FontWeight.bold,
                        color: const Color(0xFF1E1916),
                      ),
                    ),
                    const SizedBox(height: 12),
                    SizedBox(
                      height: 132,
                      child: ListView.separated(
                        scrollDirection: Axis.horizontal,
                        itemCount: images.length,
                        separatorBuilder: (_, __) => const SizedBox(width: 12),
                        itemBuilder: (context, index) {
                          final imgUrl = ApiService.resolveImageUrl(
                              images[index]['imageUrl']?.toString());
                          return GestureDetector(
                            onTap: () => _openFullScreenImage(imgUrl),
                            child: ClipRRect(
                              borderRadius: BorderRadius.circular(18),
                              child: Image.network(
                                imgUrl,
                                width: 150,
                                height: 132,
                                fit: BoxFit.cover,
                                errorBuilder: (_, __, ___) => Container(
                                  width: 150,
                                  color: Colors.grey[300],
                                  child: const Icon(Icons.image_not_supported),
                                ),
                              ),
                            ),
                          );
                        },
                      ),
                    ),
                  ],
                ],
              ),
            ),
          ),
        ],
      ),
      bottomNavigationBar: Container(
        padding: const EdgeInsets.fromLTRB(22, 12, 22, 16),
        decoration: BoxDecoration(
          color: Colors.white,
          boxShadow: [
            BoxShadow(
              color: Colors.black.withValues(alpha: 0.08),
              blurRadius: 16,
              offset: const Offset(0, -4),
            ),
          ],
        ),
        child: SafeArea(
          top: false,
          child: Row(
            children: [
              Expanded(
                child: Column(
                  mainAxisSize: MainAxisSize.min,
                  crossAxisAlignment: CrossAxisAlignment.start,
                  children: [
                    Text(
                      categoryName,
                      style: const TextStyle(
                        fontWeight: FontWeight.bold,
                        fontSize: 15,
                        color: Color(0xFF1E1916),
                      ),
                    ),
                    Text(
                      location,
                      maxLines: 1,
                      overflow: TextOverflow.ellipsis,
                      style: const TextStyle(
                        fontSize: 12,
                        color: Color(0xFF6F655B),
                      ),
                    ),
                  ],
                ),
              ),
              const SizedBox(width: 12),
              ElevatedButton(
                style: ElevatedButton.styleFrom(
                  backgroundColor: const Color(0xFF9B3C2D),
                  foregroundColor: Colors.white,
                  shape: const StadiumBorder(),
                  padding: const EdgeInsets.symmetric(
                      horizontal: 22, vertical: 14),
                ),
                onPressed: _openAskQuestionSheet,
                child: const Text(
                  'Ask a Question',
                  style: TextStyle(fontWeight: FontWeight.bold),
                ),
              ),
            ],
          ),
        ),
      ),
    );
  }

  Widget _circleOverlayButton({
    required IconData icon,
    required VoidCallback onPressed,
  }) {
    return Material(
      color: Colors.black.withValues(alpha: 0.36),
      shape: const CircleBorder(),
      child: IconButton(
        icon: Icon(icon, color: Colors.white, size: 20),
        onPressed: onPressed,
      ),
    );
  }

  Widget _quickInfoCell(IconData icon, String label) {
    return Expanded(
      child: Column(
        children: [
          Icon(icon, size: 20, color: const Color(0xFF9B3C2D)),
          const SizedBox(height: 4),
          Text(
            label,
            maxLines: 1,
            overflow: TextOverflow.ellipsis,
            textAlign: TextAlign.center,
            style: const TextStyle(
              fontSize: 12,
              fontWeight: FontWeight.w600,
              color: Color(0xFF1E1916),
            ),
          ),
        ],
      ),
    );
  }

  Widget _verticalDivider() {
    return Container(
      height: 28,
      width: 1,
      color: const Color(0xFFEDE6DA),
    );
  }
}
