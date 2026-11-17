import 'package:flutter/material.dart';
import 'package:atlas/Constants/ColorsApp.dart';
import 'package:atlas/Components/FinUi.dart';
import 'package:atlas/Components/Logo.dart';
import 'package:atlas/Components/FinLabel.dart';

class MainSidebar extends StatelessWidget {
  const MainSidebar({
    super.key,
    required this.collapsed,
    required this.onOverview,
    required this.onHoldings,
    required this.onSearch,
    required this.onResult,
    required this.onAbout,
    required this.onLogout,
  });
  final bool collapsed;
  final VoidCallback onOverview,
      onHoldings,
      onSearch,
      onResult,
      onAbout,
      onLogout;
  @override
  Widget build(BuildContext context) => Container(
    decoration: const BoxDecoration(
      border: Border(right: BorderSide(color: ColorsApp.borderGrey)),
    ),
    padding: EdgeInsets.symmetric(
      horizontal: collapsed ? 12 : 20,
      vertical: 24,
    ),
    child: Column(
      crossAxisAlignment: CrossAxisAlignment.stretch,
      children: [
        Row(
          children: [
            const Logo(width: 36, height: 36),
            if (!collapsed) ...[
              const SizedBox(width: 12),
              Expanded(
                child: Column(
                  crossAxisAlignment: CrossAxisAlignment.start,
                  children: [
                    const FittedBox(
                      alignment: Alignment.centerLeft,
                      child: FinLabel(),
                    ),
                    Text(
                      'Инвестиционный портфель',
                      style: finText(11, color: ColorsApp.hintGrey),
                    ),
                  ],
                ),
              ),
            ],
          ],
        ),
        const SizedBox(height: 24),
        _nav(
          'Обзор',
          Icons.space_dashboard_outlined,
          collapsed,
          onOverview,
          selected: true,
        ),
        _nav(
          'Активы',
          Icons.account_balance_wallet_outlined,
          collapsed,
          onHoldings,
        ),
        _nav('Найти актив', Icons.search, collapsed, onSearch),
        _nav('Результат', Icons.query_stats, collapsed, onResult),
        const Spacer(),
        const Divider(),
        _nav('Выйти', Icons.logout, collapsed, onLogout),
      ],
    ),
  );
  Widget _nav(
    String label,
    IconData icon,
    bool collapsed,
    VoidCallback action, {
    bool selected = false,
  }) => Padding(
    padding: const EdgeInsets.only(bottom: 6),
    child: Semantics(
      selected: selected,
      button: true,
      child: Tooltip(
        message: collapsed ? label : '',
        child: Material(
          color: selected
              ? ColorsApp.textWhiteGrey.withValues(alpha: 0.10)
              : Colors.transparent,
          borderRadius: BorderRadius.circular(5),
          child: InkWell(
            onTap: action,
            borderRadius: BorderRadius.circular(5),
            child: SizedBox(
              height: 48,
              child: Padding(
                padding: EdgeInsets.symmetric(horizontal: collapsed ? 0 : 12),
                child: Row(
                  mainAxisAlignment: collapsed
                      ? MainAxisAlignment.center
                      : MainAxisAlignment.start,
                  children: [
                    Icon(
                      icon,
                      color: selected ? ColorsApp.textBlue : ColorsApp.hintGrey,
                    ),
                    if (!collapsed) ...[
                      const SizedBox(width: 12),
                      Expanded(child: Text(label, style: finText(14))),
                    ],
                  ],
                ),
              ),
            ),
          ),
        ),
      ),
    ),
  );
}
