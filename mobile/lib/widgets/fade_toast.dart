import 'package:flutter/material.dart';

void showFadeToast(
  BuildContext context,
  String message, {
  Color color = const Color(0xFF2E6F40),
}) {
  final overlay = Overlay.of(context, rootOverlay: true);
  late OverlayEntry entry;
  entry = OverlayEntry(
    builder: (_) => _FadeToastBubble(
      message: message,
      color: color,
      onDismissed: () => entry.remove(),
    ),
  );
  overlay.insert(entry);
}

InputDecoration sheetInputDecoration(
  String label, {
  IconData? icon,
  String? hint,
}) {
  return InputDecoration(
    labelText: label,
    hintText: hint,
    prefixIcon:
        icon != null ? Icon(icon, color: const Color(0xFF6F655B), size: 20) : null,
    filled: true,
    fillColor: const Color(0xFFFAF8F4),
    border: OutlineInputBorder(
      borderRadius: BorderRadius.circular(16),
      borderSide: const BorderSide(color: Color(0xFFE6DFD3)),
    ),
    enabledBorder: OutlineInputBorder(
      borderRadius: BorderRadius.circular(16),
      borderSide: const BorderSide(color: Color(0xFFE6DFD3)),
    ),
    focusedBorder: OutlineInputBorder(
      borderRadius: BorderRadius.circular(16),
      borderSide: const BorderSide(color: Color(0xFF9B3C2D), width: 1.5),
    ),
  );
}

Widget sheetDragHandle() {
  return Center(
    child: Container(
      width: 40,
      height: 4,
      margin: const EdgeInsets.only(bottom: 16),
      decoration: BoxDecoration(
        color: const Color(0xFFDCD4C8),
        borderRadius: BorderRadius.circular(2),
      ),
    ),
  );
}

class _FadeToastBubble extends StatefulWidget {
  final String message;
  final Color color;
  final VoidCallback onDismissed;

  const _FadeToastBubble({
    required this.message,
    required this.color,
    required this.onDismissed,
  });

  @override
  State<_FadeToastBubble> createState() => _FadeToastBubbleState();
}

class _FadeToastBubbleState extends State<_FadeToastBubble> {
  double _opacity = 0.0;

  @override
  void initState() {
    super.initState();
    WidgetsBinding.instance.addPostFrameCallback((_) {
      if (mounted) setState(() => _opacity = 1.0);
    });
    Future.delayed(const Duration(milliseconds: 1200), () {
      if (mounted) setState(() => _opacity = 0.0);
    });
    Future.delayed(const Duration(milliseconds: 1550), () {
      widget.onDismissed();
    });
  }

  @override
  Widget build(BuildContext context) {
    return Positioned(
      top: MediaQuery.of(context).padding.top + 16,
      left: 24,
      right: 24,
      child: IgnorePointer(
        child: Center(
          child: AnimatedOpacity(
            opacity: _opacity,
            duration: const Duration(milliseconds: 300),
            curve: Curves.easeOut,
            child: Material(
              color: Colors.transparent,
              child: Container(
                padding:
                    const EdgeInsets.symmetric(horizontal: 16, vertical: 10),
                decoration: BoxDecoration(
                  color: widget.color.withValues(alpha: 0.94),
                  borderRadius: BorderRadius.circular(24),
                  boxShadow: [
                    BoxShadow(
                      color: Colors.black.withValues(alpha: 0.14),
                      blurRadius: 16,
                      offset: const Offset(0, 6),
                    ),
                  ],
                ),
                child: Row(
                  mainAxisSize: MainAxisSize.min,
                  children: [
                    const Icon(Icons.check_circle_outline,
                        color: Colors.white, size: 16),
                    const SizedBox(width: 8),
                    Flexible(
                      child: Text(
                        widget.message,
                        style: const TextStyle(
                          color: Colors.white,
                          fontSize: 13,
                          fontWeight: FontWeight.w600,
                        ),
                      ),
                    ),
                  ],
                ),
              ),
            ),
          ),
        ),
      ),
    );
  }
}
