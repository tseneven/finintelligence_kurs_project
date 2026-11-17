import 'package:atlas/Routes.dart';
import 'package:flutter/material.dart';

class MaterialAppFrame extends StatelessWidget {
  @override
  Widget build(BuildContext context) {
    return MaterialApp(
      initialRoute: Uri.base.fragment.startsWith('/asset/')
          ? Uri.base.fragment
          : 'main',
      debugShowCheckedModeBanner: false,
      routes: Routes.routes,
      onGenerateRoute: Routes.generate,
    );
  }
}
