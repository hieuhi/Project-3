import 'package:flutter/material.dart';
import 'package:google_fonts/google_fonts.dart';
import 'package:provider/provider.dart';
import '../models/heritage_site.dart';
import '../models/other_location.dart';
import '../providers/auth_provider.dart';
import '../services/api_service.dart';
import '../widgets/fade_toast.dart';
import 'detail_screen.dart';
import 'edit_profile_screen.dart';
import 'login_screen.dart';

class HomeScreen extends StatefulWidget {
  const HomeScreen({super.key});
  @override
  State<HomeScreen> createState() => _HomeScreenState();
}

class _HomeScreenState extends State<HomeScreen> {
  List<HeritageSite> _sites = [];
  List<OtherLocation> _otherLocations = [];
  List<String> _categories = ['All'];
  String _selectedCategory = 'All';
  String _searchQuery = '';
  bool _isLoading = true;
  final _searchController = TextEditingController();
  final _bellKey = GlobalKey();

  @override
  void initState() {
    super.initState();
    _loadData();
  }

  @override
  void dispose() {
    _searchController.dispose();
    super.dispose();
  }

  Future<void> _loadData() async {
    setState(() => _isLoading = true);
    try {
      final results = await Future.wait([
        ApiService.get('/api/heritage-sites?pageSize=50'),
        ApiService.get('/api/Categories').catchError((_) => []),
        ApiService.get('/api/other-locations').catchError((_) => []),
      ]);

      final sitesRes = results[0];
      final items =
          (sitesRes is Map ? sitesRes['items'] : sitesRes) as List? ?? [];
      final catsRaw = results[1] as List? ?? [];
      final otherRaw = results[2] as List? ?? [];

      final catNames = catsRaw
          .map((c) => (c is Map ? (c['name'] ?? '') : '').toString())
          .where((n) => n.isNotEmpty)
          .toList();

      if (!mounted) return;
      setState(() {
        _sites = items.map((e) => HeritageSite.fromJson(e)).toList();
        _categories = ['All', ...catNames];
        _otherLocations = otherRaw
            .map((e) => OtherLocation.fromJson(e))
            .where((o) => o.isActive)
            .toList();
        _isLoading = false;
      });
    } catch (_) {
      if (mounted) setState(() => _isLoading = false);
    }
  }

  List<HeritageSite> get _filteredSites {
    return _sites.where((site) {
      final matchesCat = _selectedCategory == 'All' ||
          site.categoryName.toLowerCase() == _selectedCategory.toLowerCase();
      final q = _searchQuery.trim().toLowerCase();
      final matchesQuery = q.isEmpty ||
          site.name.toLowerCase().contains(q) ||
          site.location.toLowerCase().contains(q) ||
          site.categoryName.toLowerCase().contains(q);
      return matchesCat && matchesQuery;
    }).toList();
  }

  IconData _categoryIcon(String cat) {
    final c = cat.toLowerCase();
    if (c.contains('fort')) return Icons.fort_outlined;
    if (c.contains('palace')) return Icons.account_balance_outlined;
    if (c.contains('museum')) return Icons.museum_outlined;
    if (c.contains('temple')) return Icons.temple_buddhist_outlined;
    if (c.contains('monument')) return Icons.apartment_outlined;
    return Icons.explore_outlined;
  }

  void _openQuickInviteSheet(HeritageSite site) {
    final auth = context.read<AuthProvider>();
    if (!auth.isAuthenticated) {
      Navigator.push(
        context,
        MaterialPageRoute(builder: (_) => const LoginScreen()),
      );
      return;
    }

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
                'Invite Friends to ${site.name}',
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
                              'heritageSiteId': site.id,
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

  void _openNotificationsSheet() {
    final auth = context.read<AuthProvider>();
    final box = _bellKey.currentContext?.findRenderObject() as RenderBox?;
    double topOffset = MediaQuery.of(context).padding.top + 64;
    if (box != null) {
      final pos = box.localToGlobal(Offset.zero);
      topOffset = pos.dy + box.size.height + 8;
    }

    showGeneralDialog(
      context: context,
      barrierDismissible: true,
      barrierLabel: 'Notifications',
      barrierColor: Colors.black.withValues(alpha: 0.12),
      transitionDuration: const Duration(milliseconds: 240),
      pageBuilder: (ctx, _, __) {
        return Material(
          color: Colors.transparent,
          child: Container(
            width: 310,
            constraints: const BoxConstraints(maxHeight: 340),
            padding: const EdgeInsets.fromLTRB(16, 12, 16, 16),
            decoration: BoxDecoration(
              color: Colors.white,
              borderRadius: BorderRadius.circular(20),
              boxShadow: [
                BoxShadow(
                  color: Colors.black.withValues(alpha: 0.14),
                  blurRadius: 24,
                  offset: const Offset(0, 10),
                ),
              ],
            ),
            child: Column(
              mainAxisSize: MainAxisSize.min,
              crossAxisAlignment: CrossAxisAlignment.start,
              children: [
                Row(
                  mainAxisAlignment: MainAxisAlignment.spaceBetween,
                  children: [
                    Text(
                      'Notifications',
                      style: GoogleFonts.playfairDisplay(
                        fontSize: 19,
                        fontWeight: FontWeight.bold,
                        color: const Color(0xFF1E1916),
                      ),
                    ),
                    IconButton(
                      visualDensity: VisualDensity.compact,
                      icon: const Icon(Icons.close_rounded,
                          size: 18, color: Color(0xFF6F655B)),
                      onPressed: () => Navigator.pop(ctx),
                    ),
                  ],
                ),
                const Divider(height: 12, color: Color(0xFFF0EAE0)),
                if (!auth.isAuthenticated)
                  Padding(
                    padding: const EdgeInsets.symmetric(vertical: 16),
                    child: Center(
                      child: Column(
                        mainAxisSize: MainAxisSize.min,
                        children: [
                          const Icon(Icons.notifications_none_rounded,
                              size: 36, color: Color(0xFF9B3C2D)),
                          const SizedBox(height: 8),
                          const Text(
                            'Sign in to see updates and replies.',
                            textAlign: TextAlign.center,
                            style: TextStyle(
                              fontSize: 13,
                              color: Color(0xFF6F655B),
                            ),
                          ),
                          const SizedBox(height: 12),
                          ElevatedButton(
                            style: ElevatedButton.styleFrom(
                              backgroundColor: const Color(0xFF9B3C2D),
                              shape: const StadiumBorder(),
                              padding: const EdgeInsets.symmetric(
                                  horizontal: 20, vertical: 10),
                            ),
                            onPressed: () {
                              Navigator.pop(ctx);
                              Navigator.push(
                                context,
                                MaterialPageRoute(
                                    builder: (_) => const LoginScreen()),
                              );
                            },
                            child: const Text('Sign In',
                                style: TextStyle(
                                    color: Colors.white, fontSize: 13)),
                          ),
                        ],
                      ),
                    ),
                  )
                else
                  Flexible(
                    child: FutureBuilder<List<dynamic>>(
                      future: Future.wait([
                        ApiService.get('/api/queries/my')
                            .catchError((_) => []),
                        ApiService.get('/api/programme-interests/my')
                            .catchError((_) => []),
                      ]),
                      builder: (context, snapshot) {
                        if (snapshot.connectionState ==
                            ConnectionState.waiting) {
                          return const Padding(
                            padding: EdgeInsets.symmetric(vertical: 28),
                            child: Center(child: CircularProgressIndicator()),
                          );
                        }
                        final queries = (snapshot.data?[0] as List?) ?? [];
                        final regs = (snapshot.data?[1] as List?) ?? [];
                        final items = <({
                          IconData icon,
                          Color color,
                          String title,
                          String subtitle
                        })>[];

                        for (final q in queries) {
                          if (q is Map &&
                              (q['responses'] as List?)?.isNotEmpty == true) {
                            items.add((
                              icon: Icons.mark_chat_read_outlined,
                              color: const Color(0xFF2E6F40),
                              title: 'Reply on "${q['subject'] ?? 'Inquiry'}"',
                              subtitle:
                                  (q['responses'][0]['responseText'] ?? '')
                                      .toString(),
                            ));
                          }
                        }
                        for (final r in regs) {
                          if (r is Map) {
                            final status = (r['status'] as num?)?.toInt() ?? 0;
                            final statusLabel = switch (status) {
                              1 => 'Approved',
                              2 => 'Rejected',
                              _ => 'Pending',
                            };
                            items.add((
                              icon: Icons.event_available_outlined,
                              color: const Color(0xFF9B3C2D),
                              title: (r['programmeTitle'] ?? 'Event').toString(),
                              subtitle: 'Status: $statusLabel',
                            ));
                          }
                        }

                        if (items.isEmpty) {
                          return const Padding(
                            padding: EdgeInsets.symmetric(vertical: 24),
                            child: Center(
                              child: Text(
                                'No new notifications yet.',
                                style: TextStyle(
                                  fontSize: 13,
                                  color: Color(0xFF6F655B),
                                ),
                              ),
                            ),
                          );
                        }

                        return ListView.separated(
                          shrinkWrap: true,
                          itemCount: items.length,
                          separatorBuilder: (_, __) =>
                              const SizedBox(height: 8),
                          itemBuilder: (_, i) {
                            final n = items[i];
                            return Container(
                              padding: const EdgeInsets.all(10),
                              decoration: BoxDecoration(
                                color: const Color(0xFFFAF8F4),
                                borderRadius: BorderRadius.circular(14),
                              ),
                              child: Row(
                                crossAxisAlignment: CrossAxisAlignment.start,
                                children: [
                                  Container(
                                    padding: const EdgeInsets.all(6),
                                    decoration: BoxDecoration(
                                      color: n.color.withValues(alpha: 0.12),
                                      shape: BoxShape.circle,
                                    ),
                                    child:
                                        Icon(n.icon, color: n.color, size: 16),
                                  ),
                                  const SizedBox(width: 10),
                                  Expanded(
                                    child: Column(
                                      crossAxisAlignment:
                                          CrossAxisAlignment.start,
                                      children: [
                                        Text(
                                          n.title,
                                          maxLines: 1,
                                          overflow: TextOverflow.ellipsis,
                                          style: const TextStyle(
                                            fontWeight: FontWeight.bold,
                                            fontSize: 13,
                                            color: Color(0xFF1E1916),
                                          ),
                                        ),
                                        const SizedBox(height: 2),
                                        Text(
                                          n.subtitle,
                                          maxLines: 2,
                                          overflow: TextOverflow.ellipsis,
                                          style: const TextStyle(
                                            fontSize: 12,
                                            color: Color(0xFF6F655B),
                                          ),
                                        ),
                                      ],
                                    ),
                                  ),
                                ],
                              ),
                            );
                          },
                        );
                      },
                    ),
                  ),
              ],
            ),
          ),
        );
      },
      transitionBuilder: (_, anim, __, child) {
        final scale = CurvedAnimation(
          parent: anim,
          curve: Curves.easeOutBack,
          reverseCurve: Curves.easeIn,
        );
        return Stack(
          children: [
            Positioned(
              top: topOffset,
              right: 20,
              child: ScaleTransition(
                alignment: Alignment.topRight,
                scale: scale,
                child: FadeTransition(
                  opacity: anim,
                  child: child,
                ),
              ),
            ),
          ],
        );
      },
    );
  }

  @override
  Widget build(BuildContext context) {
    final auth = context.watch<AuthProvider>();
    final filtered = _filteredSites;

    return Scaffold(
      backgroundColor: const Color(0xFFFAF8F4),
      body: SafeArea(
        bottom: false,
        child: _isLoading
            ? const Center(child: CircularProgressIndicator())
            : RefreshIndicator(
                onRefresh: _loadData,
                child: ListView(
                  padding: const EdgeInsets.fromLTRB(20, 12, 20, 110),
                  children: [
                    Row(
                      mainAxisAlignment: MainAxisAlignment.spaceBetween,
                      children: [
                        Text(
                          'Explore',
                          style: GoogleFonts.playfairDisplay(
                            fontSize: 32,
                            fontWeight: FontWeight.bold,
                            color: const Color(0xFF1E1916),
                          ),
                        ),
                        Row(
                          mainAxisSize: MainAxisSize.min,
                          children: [
                            Container(
                              key: _bellKey,
                              decoration: BoxDecoration(
                                color: Colors.white,
                                shape: BoxShape.circle,
                                boxShadow: [
                                  BoxShadow(
                                    color: Colors.black.withValues(alpha: 0.06),
                                    blurRadius: 12,
                                    offset: const Offset(0, 4),
                                  ),
                                ],
                              ),
                              child: IconButton(
                                icon: const Icon(
                                  Icons.notifications_none_rounded,
                                  color: Color(0xFF1E1916),
                                ),
                                tooltip: 'Notifications',
                                onPressed: _openNotificationsSheet,
                              ),
                            ),
                            const SizedBox(width: 8),
                            if (auth.isAuthenticated)
                              InkWell(
                                borderRadius: BorderRadius.circular(24),
                                onTap: () => Navigator.push(
                                  context,
                                  MaterialPageRoute(
                                    builder: (_) => const EditProfileScreen(),
                                  ),
                                ),
                                child: Container(
                                  padding: const EdgeInsets.fromLTRB(
                                      6, 6, 12, 6),
                                  decoration: BoxDecoration(
                                    color: Colors.white,
                                    borderRadius: BorderRadius.circular(24),
                                    boxShadow: [
                                      BoxShadow(
                                        color:
                                            Colors.black.withValues(alpha: 0.06),
                                        blurRadius: 12,
                                        offset: const Offset(0, 4),
                                      ),
                                    ],
                                  ),
                                  child: Row(
                                    mainAxisSize: MainAxisSize.min,
                                    children: [
                                      CircleAvatar(
                                        radius: 14,
                                        backgroundColor:
                                            const Color(0xFF9B3C2D),
                                        child: Text(
                                          (auth.user?['username'] ?? 'U')[0]
                                              .toUpperCase(),
                                          style: const TextStyle(
                                            color: Colors.white,
                                            fontSize: 12,
                                            fontWeight: FontWeight.bold,
                                          ),
                                        ),
                                      ),
                                      const SizedBox(width: 6),
                                      ConstrainedBox(
                                        constraints:
                                            const BoxConstraints(maxWidth: 80),
                                        child: Text(
                                          (auth.user?['username'] ?? 'User')
                                              .toString(),
                                          maxLines: 1,
                                          overflow: TextOverflow.ellipsis,
                                          style: const TextStyle(
                                            fontSize: 13,
                                            fontWeight: FontWeight.w600,
                                            color: Color(0xFF1E1916),
                                          ),
                                        ),
                                      ),
                                    ],
                                  ),
                                ),
                              )
                            else
                              Container(
                                decoration: BoxDecoration(
                                  color: Colors.white,
                                  shape: BoxShape.circle,
                                  boxShadow: [
                                    BoxShadow(
                                      color:
                                          Colors.black.withValues(alpha: 0.06),
                                      blurRadius: 12,
                                      offset: const Offset(0, 4),
                                    ),
                                  ],
                                ),
                                child: IconButton(
                                  icon: const Icon(
                                    Icons.person_outline_rounded,
                                    color: Color(0xFF1E1916),
                                  ),
                                  tooltip: 'Sign In',
                                  onPressed: () => Navigator.push(
                                    context,
                                    MaterialPageRoute(
                                        builder: (_) => const LoginScreen()),
                                  ),
                                ),
                              ),
                          ],
                        ),
                      ],
                    ),
                    const SizedBox(height: 16),
                    Container(
                      padding: const EdgeInsets.symmetric(
                          horizontal: 14, vertical: 4),
                      decoration: BoxDecoration(
                        color: Colors.white,
                        borderRadius: BorderRadius.circular(32),
                        boxShadow: [
                          BoxShadow(
                            color: Colors.black.withValues(alpha: 0.06),
                            blurRadius: 18,
                            offset: const Offset(0, 6),
                          ),
                        ],
                      ),
                      child: Row(
                        children: [
                          const Icon(Icons.search_rounded,
                              color: Color(0xFF1E1916)),
                          const SizedBox(width: 10),
                          Expanded(
                            child: TextField(
                              controller: _searchController,
                              onChanged: (v) =>
                                  setState(() => _searchQuery = v),
                              decoration: const InputDecoration(
                                hintText: 'Where to? Search heritage sites...',
                                hintStyle: TextStyle(
                                  color: Color(0xFF6F655B),
                                  fontSize: 14,
                                ),
                                border: InputBorder.none,
                              ),
                            ),
                          ),
                          if (_searchQuery.isNotEmpty)
                            IconButton(
                              icon: const Icon(Icons.close, size: 18),
                              onPressed: () {
                                _searchController.clear();
                                setState(() => _searchQuery = '');
                              },
                            ),
                        ],
                      ),
                    ),
                    const SizedBox(height: 16),
                    SizedBox(
                      height: 40,
                      child: ListView.separated(
                        scrollDirection: Axis.horizontal,
                        itemCount: _categories.length,
                        separatorBuilder: (_, __) => const SizedBox(width: 8),
                        itemBuilder: (context, idx) {
                          final cat = _categories[idx];
                          final selected = _selectedCategory == cat;
                          return InkWell(
                            borderRadius: BorderRadius.circular(24),
                            onTap: () =>
                                setState(() => _selectedCategory = cat),
                            child: AnimatedContainer(
                              duration: const Duration(milliseconds: 180),
                              padding: const EdgeInsets.symmetric(
                                  horizontal: 14, vertical: 8),
                              decoration: BoxDecoration(
                                color: selected
                                    ? const Color(0xFF9B3C2D)
                                    : Colors.white,
                                borderRadius: BorderRadius.circular(24),
                                border: Border.all(
                                  color: selected
                                      ? const Color(0xFF9B3C2D)
                                      : const Color(0xFFE6DFD3),
                                ),
                              ),
                              child: Row(
                                mainAxisSize: MainAxisSize.min,
                                children: [
                                  Icon(
                                    _categoryIcon(cat),
                                    size: 16,
                                    color: selected
                                        ? Colors.white
                                        : const Color(0xFF1E1916),
                                  ),
                                  const SizedBox(width: 6),
                                  Text(
                                    cat,
                                    style: TextStyle(
                                      fontSize: 13,
                                      fontWeight: FontWeight.w600,
                                      color: selected
                                          ? Colors.white
                                          : const Color(0xFF1E1916),
                                    ),
                                  ),
                                ],
                              ),
                            ),
                          );
                        },
                      ),
                    ),
                    const SizedBox(height: 20),
                    if (filtered.isEmpty)
                      const Padding(
                        padding: EdgeInsets.symmetric(vertical: 48),
                        child: Center(
                          child: Text(
                            'No matching heritage sites found.',
                            style: TextStyle(color: Colors.grey, fontSize: 16),
                          ),
                        ),
                      )
                    else
                      ...filtered
                          .map((site) => _buildFullBleedCard(context, site)),
                    if (_otherLocations.isNotEmpty) ...[
                      const SizedBox(height: 10),
                      Text(
                        'Other Heritage Locations',
                        style: GoogleFonts.playfairDisplay(
                          fontSize: 22,
                          fontWeight: FontWeight.bold,
                          color: const Color(0xFF1E1916),
                        ),
                      ),
                      const SizedBox(height: 12),
                      SizedBox(
                        height: 200,
                        child: ListView.separated(
                          scrollDirection: Axis.horizontal,
                          itemCount: _otherLocations.length,
                          separatorBuilder: (_, __) =>
                              const SizedBox(width: 12),
                          itemBuilder: (context, index) {
                            final loc = _otherLocations[index];
                            return SizedBox(
                              width: 210,
                              child: Container(
                                clipBehavior: Clip.antiAlias,
                                decoration: BoxDecoration(
                                  color: Colors.white,
                                  borderRadius: BorderRadius.circular(20),
                                  boxShadow: [
                                    BoxShadow(
                                      color:
                                          Colors.black.withValues(alpha: 0.06),
                                      blurRadius: 12,
                                      offset: const Offset(0, 4),
                                    ),
                                  ],
                                ),
                                child: Column(
                                  crossAxisAlignment: CrossAxisAlignment.start,
                                  children: [
                                    if (loc.imageUrl.isNotEmpty)
                                      Image.network(
                                        loc.imageUrl,
                                        height: 112,
                                        width: double.infinity,
                                        fit: BoxFit.cover,
                                        errorBuilder: (_, __, ___) => Container(
                                          height: 112,
                                          color: Colors.grey[300],
                                          child: const Center(
                                            child: Icon(Icons.location_city,
                                                color: Colors.grey),
                                          ),
                                        ),
                                      )
                                    else
                                      Container(
                                        height: 112,
                                        color: Colors.grey[300],
                                        child: const Center(
                                          child: Icon(Icons.location_city,
                                              color: Colors.grey),
                                        ),
                                      ),
                                    Padding(
                                      padding: const EdgeInsets.all(12),
                                      child: Column(
                                        crossAxisAlignment:
                                            CrossAxisAlignment.start,
                                        children: [
                                          Text(
                                            loc.name,
                                            maxLines: 1,
                                            overflow: TextOverflow.ellipsis,
                                            style: GoogleFonts.playfairDisplay(
                                              fontSize: 16,
                                              fontWeight: FontWeight.bold,
                                            ),
                                          ),
                                          const SizedBox(height: 4),
                                          Text(
                                            loc.location,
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
                                  ],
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
    );
  }

  Widget _buildFullBleedCard(BuildContext context, HeritageSite site) {
    return GestureDetector(
      onTap: () => Navigator.push(
        context,
        MaterialPageRoute(builder: (_) => DetailScreen(slug: site.slug)),
      ),
      child: Container(
        height: 290,
        margin: const EdgeInsets.only(bottom: 18),
        clipBehavior: Clip.antiAlias,
        decoration: BoxDecoration(
          borderRadius: BorderRadius.circular(24),
          color: const Color(0xFF211C19),
          boxShadow: [
            BoxShadow(
              color: Colors.black.withValues(alpha: 0.12),
              blurRadius: 20,
              offset: const Offset(0, 8),
            ),
          ],
        ),
        child: Stack(
          fit: StackFit.expand,
          children: [
            if (site.imageUrl.isNotEmpty)
              Image.network(
                site.imageUrl,
                fit: BoxFit.cover,
                errorBuilder: (_, __, ___) => Container(
                  color: const Color(0xFF2E2622),
                  child: const Icon(Icons.image_not_supported,
                      size: 48, color: Colors.white54),
                ),
              )
            else
              Container(
                color: const Color(0xFF2E2622),
                child: const Icon(Icons.account_balance,
                    size: 48, color: Colors.white54),
              ),
            DecoratedBox(
              decoration: BoxDecoration(
                gradient: LinearGradient(
                  begin: Alignment.topCenter,
                  end: Alignment.bottomCenter,
                  colors: [
                    Colors.black.withValues(alpha: 0.08),
                    Colors.black.withValues(alpha: 0.15),
                    Colors.black.withValues(alpha: 0.80),
                  ],
                  stops: const [0.0, 0.45, 1.0],
                ),
              ),
            ),
            Positioned(
              top: 14,
              right: 14,
              child: Material(
                color: Colors.black.withValues(alpha: 0.38),
                shape: const CircleBorder(),
                child: IconButton(
                  icon: const Icon(Icons.share_outlined,
                      color: Colors.white, size: 20),
                  tooltip: 'Invite Friends',
                  onPressed: () => _openQuickInviteSheet(site),
                ),
              ),
            ),
            Positioned(
              left: 18,
              right: 18,
              bottom: 18,
              child: Column(
                crossAxisAlignment: CrossAxisAlignment.start,
                children: [
                  Text(
                    site.name,
                    maxLines: 2,
                    overflow: TextOverflow.ellipsis,
                    style: GoogleFonts.playfairDisplay(
                      fontSize: 24,
                      fontWeight: FontWeight.bold,
                      color: Colors.white,
                      height: 1.15,
                    ),
                  ),
                  const SizedBox(height: 4),
                  Text(
                    site.description.isNotEmpty
                        ? site.description
                        : site.location,
                    maxLines: 1,
                    overflow: TextOverflow.ellipsis,
                    style: const TextStyle(
                      color: Colors.white70,
                      fontSize: 13,
                    ),
                  ),
                  const SizedBox(height: 12),
                  Row(
                    mainAxisAlignment: MainAxisAlignment.spaceBetween,
                    children: [
                      Flexible(
                        child: Text(
                          site.location,
                          maxLines: 1,
                          overflow: TextOverflow.ellipsis,
                          style: const TextStyle(
                            color: Colors.white,
                            fontSize: 13,
                            fontWeight: FontWeight.w600,
                          ),
                        ),
                      ),
                      const SizedBox(width: 8),
                      Container(
                        padding: const EdgeInsets.symmetric(
                            horizontal: 10, vertical: 5),
                        decoration: BoxDecoration(
                          color: Colors.white.withValues(alpha: 0.22),
                          borderRadius: BorderRadius.circular(16),
                        ),
                        child: Text(
                          site.categoryName.isNotEmpty
                              ? site.categoryName
                              : 'Heritage',
                          style: const TextStyle(
                            color: Colors.white,
                            fontSize: 11,
                            fontWeight: FontWeight.w600,
                          ),
                        ),
                      ),
                    ],
                  ),
                ],
              ),
            ),
          ],
        ),
      ),
    );
  }
}
