import 'package:flutter/material.dart';
import 'package:intl/intl.dart';
import '../models/programme.dart';
import '../services/api_service.dart';
import 'programme_detail_screen.dart';

class ProgrammesScreen extends StatefulWidget {
  const ProgrammesScreen({super.key});
  @override
  State<ProgrammesScreen> createState() => _ProgrammesScreenState();
}

class _ProgrammesScreenState extends State<ProgrammesScreen> {
  List<Programme> _programmes = [];
  bool _isLoading = true;

  @override
  void initState() {
    super.initState();
    _loadProgrammes();
  }

  Future<void> _loadProgrammes() async {
    try {
      final res = await ApiService.get('/api/programmes');
      final items = res as List;
      setState(() {
        // Chỉ lấy các sự kiện đang active
        _programmes = items
            .where((e) => e['isActive'] == true)
            .map((e) => Programme.fromJson(e))
            .toList();
        _isLoading = false;
      });
    } catch (e) {
      setState(() => _isLoading = false);
    }
  }

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      backgroundColor: const Color(0xFFF4EFE6),
      appBar: AppBar(
        backgroundColor: const Color(0xFF211C19),
        foregroundColor: Colors.white,
        title: const Text('Sự kiện & Lễ hội'),
      ),
      body: _isLoading 
        ? const Center(child: CircularProgressIndicator())
        : _programmes.isEmpty 
          ? const Center(child: Text('Chưa có sự kiện nào sắp diễn ra.'))
          : ListView.builder(
              padding: const EdgeInsets.all(16),
              itemCount: _programmes.length,
              itemBuilder: (context, index) {
                final prog = _programmes[index];
                return Card(
                  margin: const EdgeInsets.only(bottom: 16),
                  clipBehavior: Clip.antiAlias,
                  shape: RoundedRectangleBorder(borderRadius: BorderRadius.circular(12)),
                  child: InkWell(
                    onTap: () => Navigator.push(context, MaterialPageRoute(builder: (_) => ProgrammeDetailScreen(programme: prog))),
                    child: Column(
                    crossAxisAlignment: CrossAxisAlignment.start,
                    children: [
                      if (prog.imageUrl.isNotEmpty)
                        Image.network(
                          prog.imageUrl, 
                          height: 180, 
                          width: double.infinity, 
                          fit: BoxFit.cover,
                          errorBuilder: (context, error, stackTrace) => Container(
                            height: 180,
                            color: Colors.grey[300],
                            child: const Icon(Icons.image_not_supported, size: 50, color: Colors.grey),
                          ),
                        )
                      else
                        Container(
                          height: 180,
                          color: Colors.grey[300],
                          child: const Icon(Icons.event, size: 50, color: Colors.grey),
                        ),
                      
                      Padding(
                        padding: const EdgeInsets.all(16),
                        child: Column(
                          crossAxisAlignment: CrossAxisAlignment.start,
                          children: [
                            Container(
                              padding: const EdgeInsets.symmetric(horizontal: 8, vertical: 4),
                              decoration: BoxDecoration(
                                color: const Color(0xFF9B3C2D),
                                borderRadius: BorderRadius.circular(4),
                              ),
                              child: Text(
                                DateFormat('dd/MM/yyyy').format(prog.startDate),
                                style: const TextStyle(color: Colors.white, fontSize: 12, fontWeight: FontWeight.bold),
                              ),
                            ),
                            const SizedBox(height: 12),
                            Text(prog.title, style: const TextStyle(fontSize: 20, fontFamily: 'serif', fontWeight: FontWeight.bold)),
                            const SizedBox(height: 8),
                            Row(
                              children: [
                                const Icon(Icons.location_on, size: 16, color: Colors.grey),
                                const SizedBox(width: 4),
                                Expanded(child: Text(prog.location, style: const TextStyle(color: Colors.grey), overflow: TextOverflow.ellipsis)),
                              ],
                            ),
                            const SizedBox(height: 12),
                            Text(prog.description, maxLines: 2, overflow: TextOverflow.ellipsis, style: const TextStyle(color: Colors.black87)),
                          ],
                        ),
                      )
                    ],
                  ),
                  ),
                );
              },
            ),
    );
  }
}