import 'package:atlas/Modules/Auth/Screens/AuthScreen.dart';
import 'package:atlas/Modules/Auth/Screens/RegisterScreen.dart';
import 'package:atlas/Modules/Main/Screen/MainScreen.dart';
import 'package:flutter/material.dart';
import 'package:atlas/Modules/Assets/Screen/AssetScreen.dart';

class Routes {
  static Route<dynamic>? generate(RouteSettings settings) {
    final name = settings.name ?? '';
    if (name.startsWith('/asset/')) {
      final id = Uri.decodeComponent(name.substring('/asset/'.length));
      return MaterialPageRoute<void>(
        settings: settings,
        builder: (_) => AssetScreen(id: id),
      );
    }
    return null;
  }

  static Map<String, WidgetBuilder> routes = {
    "auth": (context) => AuthScreen(),
    "register": (context) => RegisterScreen(),
    "main": (context) => MainScreen(),
  };
}
