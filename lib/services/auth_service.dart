import 'dart:convert';
import 'package:http/http.dart' as http;

class AuthService {
  final String baseUrl = "https://localhost:7233";

  Future<String> login(String email, String password) async {
    final res = await http.post(
      Uri.parse("$baseUrl/api/auth/login"),
      headers: {"Content-Type": "application/json"},
      body: jsonEncode({"email": email, "password": password}),
    );

    if (res.statusCode == 200) {
      final data = jsonDecode(res.body) as Map<String, dynamic>;
      final token = data["accessToken"] as String?;
      if (token == null || token.isEmpty) throw Exception("No accessToken returned");
      return token;
    }

    throw Exception(_friendlyError(res.statusCode, res.body));
  }

  // ✅ ДОБАВЬ ЭТО
  Future<void> register(String email, String password) async {
    final res = await http.post(
      Uri.parse("$baseUrl/api/auth/register"),
      headers: {"Content-Type": "application/json"},
      body: jsonEncode({"email": email, "password": password}),
    );

    if (res.statusCode == 200 || res.statusCode == 201) return;

    throw Exception(_friendlyError(res.statusCode, res.body));
  }

  String _friendlyError(int code, String body) {
    if (code == 401) return "Невірні дані для входу.";
    if (code == 403) return "Email ще не підтверджено. Перевірте пошту.";
    if (code == 400) return "Перевірте введені дані.";
    return "Помилка сервера ($code): $body";
  }
}
