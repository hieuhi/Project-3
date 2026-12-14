import 'package:flutter/material.dart';
import 'package:intl/intl.dart';
import 'package:provider/provider.dart';
import '../models/programme.dart';
import '../services/api_service.dart';
import '../providers/auth_provider.dart';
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
  bool _isSubmitting = false;
  bool _isSuccess = false;
  String? _error;

  void _submitRegistration() async {
    final auth = context.read<AuthProvider>();
    if (!auth.isAuthenticated) {
      Navigator.push(context, MaterialPageRoute(builder: (_) => const LoginScreen()));
      return;
    }

    setState(() { _isSubmitting = true; _error = null; });

    try {
      await ApiService.post('/api/programme-interests', {
        'programmeId': widget.programme.id,
        'phoneNumber': _phoneController.text.trim(),
        'message': _messageController.text.trim(),
      });
      setState(() { _isSuccess = true; });
    } catch (e) {
      setState(() { _error = e.toString().replaceFirst('Exception: ', ''); });
    } finally {
      setState(() { _isSubmitting = false; });
    }
  }

  @override
  Widget build(BuildContext context) {
    final prog = widget.programme;

    return Scaffold(
      backgroundColor: const Color(0xFFF4EFE6),
      appBar: AppBar(
        backgroundColor: const Color(0xFF211C19),
        foregroundColor: Colors.white,
        title: const Text('Event Details'),
      ),
      body: SingleChildScrollView(
        child: Column(
          crossAxisAlignment: CrossAxisAlignment.start,
          children: [
            // Cover image
            if (prog.imageUrl.isNotEmpty)
              Image.network(prog.imageUrl, height: 250, width: double.infinity, fit: BoxFit.cover)
            else
              Container(height: 250, color: const Color(0xFF211C19), child: const Center(child: Icon(Icons.event, size: 80, color: Colors.white54))),

            Padding(
              padding: const EdgeInsets.all(20),
              child: Column(
                crossAxisAlignment: CrossAxisAlignment.start,
                children: [
                  // Date
                  Container(
                    padding: const EdgeInsets.symmetric(horizontal: 10, vertical: 6),
                    decoration: BoxDecoration(color: const Color(0xFF9B3C2D), borderRadius: BorderRadius.circular(4)),
                    child: Text(DateFormat('dd/MM/yyyy').format(prog.startDate), style: const TextStyle(color: Colors.white, fontWeight: FontWeight.bold)),
                  ),
                  const SizedBox(height: 16),
                  
                  // Title & Location
                  Text(prog.title, style: const TextStyle(fontSize: 28, fontFamily: 'serif', fontWeight: FontWeight.bold)),
                  const SizedBox(height: 8),
                  Row(
                    crossAxisAlignment: CrossAxisAlignment.start,
                    children: [
                      const Padding(
                        padding: EdgeInsets.only(top: 2),
                        child: Icon(Icons.location_on, size: 18, color: Colors.grey),
                      ),
                      const SizedBox(width: 4),
                      Expanded(
                        child: Text(prog.location, style: const TextStyle(color: Colors.grey, fontSize: 16)),
                      ),
                    ],
                  ),
                  const SizedBox(height: 24),
                  const Divider(),
                  const SizedBox(height: 16),
                  
                  // Description
                  const Text('ABOUT THIS PROGRAMME', style: TextStyle(color: Color(0xFF9B3C2D), fontWeight: FontWeight.bold)),
                  const SizedBox(height: 8),
                  Text(prog.description, style: const TextStyle(fontSize: 16, height: 1.5)),
                  
                  const SizedBox(height: 32),
                  const Divider(),
                  const SizedBox(height: 16),

                  // Registration form
                  const Text('REGISTER TO ATTEND', style: TextStyle(color: Color(0xFF9B3C2D), fontWeight: FontWeight.bold)),
                  const SizedBox(height: 12),

                  if (_isSuccess)
                    Container(
                      padding: const EdgeInsets.all(16),
                      decoration: BoxDecoration(color: Colors.green[50], border: Border.all(color: Colors.green)),
                      child: const Text('Registration successful! The organizers will contact you soon.', style: TextStyle(color: Colors.green)),
                    )
                  else ...[
                    if (_error != null) ...[
                      Text(_error!, style: const TextStyle(color: Colors.red)),
                      const SizedBox(height: 12),
                    ],
                    TextField(
                      controller: _phoneController,
                      keyboardType: TextInputType.phone,
                      decoration: const InputDecoration(labelText: 'Contact Phone Number', border: OutlineInputBorder(), prefixIcon: Icon(Icons.phone)),
                    ),
                    const SizedBox(height: 12),
                    TextField(
                      controller: _messageController,
                      maxLines: 3,
                      decoration: const InputDecoration(labelText: 'Message (Optional)', border: OutlineInputBorder()),
                    ),
                    const SizedBox(height: 16),
                    SizedBox(
                      width: double.infinity,
                      height: 50,
                      child: ElevatedButton(
                        style: ElevatedButton.styleFrom(backgroundColor: const Color(0xFF9B3C2D)),
                        onPressed: _isSubmitting ? null : _submitRegistration,
                        child: _isSubmitting 
                          ? const CircularProgressIndicator(color: Colors.white) 
                          : const Text('CONFIRM REGISTRATION', style: TextStyle(color: Colors.white, fontWeight: FontWeight.bold)),
                      ),
                    ),
                  ],
                  const SizedBox(height: 40),
                ],
              ),
            )
          ],
        ),
      ),
    );
  }
}