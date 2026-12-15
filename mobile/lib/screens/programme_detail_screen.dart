import 'package:flutter/material.dart';
import 'package:google_fonts/google_fonts.dart';
import 'package:intl/intl.dart';
import 'package:provider/provider.dart';
import '../models/programme.dart';
import '../providers/auth_provider.dart';
import '../services/api_service.dart';
import '../widgets/fade_toast.dart';
import 'login_screen.dart';

class ProgrammeDetailScreen extends StatefulWidget {
  final Programme programme;
  const ProgrammeDetailScreen({super.key, required this.programme});
  @override
  State<ProgrammeDetailScreen> createState() => _ProgrammeDetailScreenState();
}

class _ProgrammeDetailScreenState extends State<ProgrammeDetailScreen> {
  final _phoneController = TextEditingController();
  final _messageController = TextEditingController();
  bool _isRegistered = false;

  @override
  void dispose() {
    _phoneController.dispose();
    _messageController.dispose();
    super.dispose();
  }

  void _openRegisterSheet() {
    final auth = context.read<AuthProvider>();
    if (!auth.isAuthenticated) {
      Navigator.push(
        context,
        MaterialPageRoute(builder: (_) => const LoginScreen()),
      );
      return;
    }

    bool isSubmitting = false;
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
                'Register for ${widget.programme.title}',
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
                controller: _phoneController,
                keyboardType: TextInputType.phone,
                decoration: sheetInputDecoration(
                  'Contact Phone Number',
                  icon: Icons.phone_outlined,
                ),
              ),
              const SizedBox(height: 12),
              TextField(
                controller: _messageController,
                maxLines: 3,
                decoration: sheetInputDecoration(
                  'Message (Optional)',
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
                  onPressed: isSubmitting
                      ? null
                      : () async {
                          setSheetState(() {
                            isSubmitting = true;
                            errorMsg = null;
                          });
                          try {
                            await ApiService.post('/api/programme-interests', {
                              'programmeId': widget.programme.id,
                              'phoneNumber': _phoneController.text.trim(),
                              'message': _messageController.text.trim(),
                            });
                            if (ctx.mounted) Navigator.pop(ctx);
                            if (mounted) {
                              setState(() => _isRegistered = true);
                              showFadeToast(
                                context,
                                'Registration successful!',
                              );
                            }
                          } catch (e) {
                            setSheetState(() {
                              isSubmitting = false;
                              errorMsg =
                                  e.toString().replaceFirst('Exception: ', '');
                            });
                          }
                        },
                  child: isSubmitting
                      ? const SizedBox(
                          height: 20,
                          width: 20,
                          child: CircularProgressIndicator(
                            color: Colors.white,
                            strokeWidth: 2,
                          ),
                        )
                      : const Text(
                          'CONFIRM REGISTRATION',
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
    final prog = widget.programme;

    return Scaffold(
      backgroundColor: Colors.white,
      body: CustomScrollView(
        slivers: [
          SliverToBoxAdapter(
            child: Stack(
              children: [
                SizedBox(
                  height: 320,
                  width: double.infinity,
                  child: prog.imageUrl.isNotEmpty
                      ? Image.network(
                          prog.imageUrl,
                          fit: BoxFit.cover,
                          errorBuilder: (_, __, ___) => Container(
                            color: const Color(0xFF211C19),
                            child: const Center(
                              child: Icon(Icons.event,
                                  size: 80, color: Colors.white54),
                            ),
                          ),
                        )
                      : Container(
                          color: const Color(0xFF211C19),
                          child: const Center(
                            child: Icon(Icons.event,
                                size: 80, color: Colors.white54),
                          ),
                        ),
                ),
                Positioned(
                  top: 0,
                  left: 16,
                  child: SafeArea(
                    child: Padding(
                      padding: const EdgeInsets.only(top: 8),
                      child: Material(
                        color: Colors.black.withValues(alpha: 0.36),
                        shape: const CircleBorder(),
                        child: IconButton(
                          icon: const Icon(Icons.arrow_back_ios_new_rounded,
                              color: Colors.white, size: 20),
                          onPressed: () => Navigator.pop(context),
                        ),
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
            child: Padding(
              padding: const EdgeInsets.fromLTRB(22, 0, 22, 32),
              child: Column(
                crossAxisAlignment: CrossAxisAlignment.start,
                children: [
                  Row(
                    crossAxisAlignment: CrossAxisAlignment.start,
                    children: [
                      Expanded(
                        child: Text(
                          prog.title,
                          style: GoogleFonts.playfairDisplay(
                            fontSize: 28,
                            fontWeight: FontWeight.bold,
                            color: const Color(0xFF1E1916),
                            height: 1.18,
                          ),
                        ),
                      ),
                      const SizedBox(width: 10),
                      Container(
                        padding: const EdgeInsets.symmetric(
                            horizontal: 10, vertical: 6),
                        decoration: BoxDecoration(
                          color: (prog.isPast
                                  ? Colors.grey
                                  : const Color(0xFF2E6F40))
                              .withValues(alpha: 0.12),
                          borderRadius: BorderRadius.circular(16),
                        ),
                        child: Text(
                          prog.isPast ? 'Ended' : 'Upcoming',
                          style: TextStyle(
                            color: prog.isPast
                                ? Colors.grey[700]
                                : const Color(0xFF2E6F40),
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
                          prog.location,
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
                        _infoCell(
                          Icons.calendar_today_outlined,
                          DateFormat('dd MMM yyyy').format(prog.startDate),
                        ),
                        _divider(),
                        _infoCell(
                          Icons.confirmation_num_outlined,
                          prog.isFree ? 'Free Entry' : 'Ticketed',
                        ),
                        _divider(),
                        _infoCell(
                          Icons.group_outlined,
                          prog.minAge != null
                              ? '${prog.minAge}+ yrs'
                              : (prog.maxParticipants != null
                                  ? '${prog.maxParticipants} spots'
                                  : 'Open to All'),
                        ),
                      ],
                    ),
                  ),
                  const SizedBox(height: 22),
                  Text(
                    'About This Programme',
                    style: GoogleFonts.playfairDisplay(
                      fontSize: 20,
                      fontWeight: FontWeight.bold,
                      color: const Color(0xFF1E1916),
                    ),
                  ),
                  const SizedBox(height: 10),
                  Text(
                    prog.description,
                    style: const TextStyle(
                      fontSize: 15,
                      height: 1.6,
                      color: Color(0xFF4B423B),
                    ),
                  ),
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
                      prog.isFree ? 'Free Admission' : 'Event Pass',
                      style: const TextStyle(
                        fontWeight: FontWeight.bold,
                        fontSize: 15,
                        color: Color(0xFF1E1916),
                      ),
                    ),
                    Text(
                      DateFormat('dd/MM/yyyy').format(prog.startDate),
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
                  backgroundColor: prog.isPast || _isRegistered
                      ? Colors.grey[500]
                      : const Color(0xFF9B3C2D),
                  foregroundColor: Colors.white,
                  shape: const StadiumBorder(),
                  padding: const EdgeInsets.symmetric(
                      horizontal: 26, vertical: 14),
                ),
                onPressed:
                    prog.isPast || _isRegistered ? null : _openRegisterSheet,
                child: Text(
                  prog.isPast
                      ? 'Closed'
                      : (_isRegistered ? 'Registered' : 'Register'),
                  style: const TextStyle(fontWeight: FontWeight.bold),
                ),
              ),
            ],
          ),
        ),
      ),
    );
  }

  Widget _infoCell(IconData icon, String label) {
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

  Widget _divider() {
    return Container(height: 28, width: 1, color: const Color(0xFFEDE6DA));
  }
}
