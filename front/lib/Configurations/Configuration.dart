import 'package:dio/dio.dart';
import 'package:dio/browser.dart';

class Configuration {
  static DataSource productionSource = DataSource("127.0.0.1", "5163");
  static DataSource localSource = DataSource("127.0.0.1", "8080");
  static String get baseUrl {
    const configuredUrl = String.fromEnvironment('API_BASE_URL');
    return configuredUrl.isEmpty ? localSource.baseUrl : configuredUrl;
  }

  static List<Controllers> controllers = [
    Controllers('login', '/api/Auth/login'),
    Controllers('register', '/api/Auth/register'),
  ];
}

class DataSource {
  String host;
  String port;

  DataSource(this.host, this.port);

  String get baseUrl => 'http://$host:$port';

  Controllers getController(String name) {
    return Configuration.controllers.singleWhere((x) => x.name == name);
  }
}

class Controllers {
  String name;
  String path;

  Controllers(this.name, this.path);
}

class ApiClient {
  final Dio dio = Dio(BaseOptions(baseUrl: Configuration.baseUrl));

  ApiClient() {
    dio.httpClientAdapter = BrowserHttpClientAdapter(withCredentials: true);
  }
}
