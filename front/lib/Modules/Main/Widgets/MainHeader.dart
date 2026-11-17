import 'package:flutter/material.dart';
import 'package:atlas/Constants/ColorsApp.dart';
import 'package:atlas/Components/FinUi.dart';
import 'package:atlas/Components/GlobalAssetSearch.dart';

class MainHeader extends StatelessWidget {
  const MainHeader({
    super.key,
    required this.mobile,
    required this.controller,
    required this.onMenu,
    required this.onExport,
  });
  final bool mobile;
  final SearchController controller;
  final VoidCallback onMenu, onExport;
  @override
  Widget build(BuildContext context) => Container(
    constraints: const BoxConstraints(minHeight: 76),
    padding: EdgeInsets.symmetric(horizontal: mobile ? 8 : 24, vertical: 12),
    decoration: const BoxDecoration(
      border: Border(bottom: BorderSide(color: ColorsApp.borderGrey)),
    ),
    child: Row(
      children: [
        if (mobile)
          IconButton(
            onPressed: () => onMenu(),
            tooltip: 'Меню',
            icon: const Icon(Icons.menu),
          ),
        Expanded(
          child: Column(
            crossAxisAlignment: CrossAxisAlignment.start,
            children: [
              Text(
                'Обзор портфеля',
                style: finText(mobile ? 20 : 23, weight: FontWeight.w600),
              ),
              Text(
                '13 ноября 2026, 18:00',
                style: finText(12, color: ColorsApp.hintGrey),
              ),
            ],
          ),
        ),
        GlobalAssetSearch(compact: mobile, controller: controller),
        const SizedBox(width: 12),
        if (mobile)
          IconButton(
            onPressed: onExport,
            tooltip: 'Экспорт CSV',
            icon: const Icon(Icons.file_download_outlined),
          )
        else
          OutlinedButton.icon(
            onPressed: onExport,
            icon: const Icon(Icons.file_download_outlined, size: 18),
            label: const Text('Экспорт CSV'),
          ),
      ],
    ),
  );
}
