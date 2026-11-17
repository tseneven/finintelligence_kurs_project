import 'dart:js_interop';
import 'package:atlas/Components/FinUi.dart';
import 'package:atlas/Constants/ColorsApp.dart';
import 'package:atlas/Helpers/CookieHelpers.dart';
import 'package:atlas/Modules/Main/Data/MainScreenData.dart';
import 'package:flutter/material.dart';
import 'package:flutter/services.dart';
import 'package:web/web.dart' as web;
import '../Widgets/PortfolioOverview.dart';
import '../Widgets/FinancialResult.dart';
import '../Widgets/AllocationPanel.dart';
import '../Widgets/PayoutsPanel.dart';
import '../Widgets/PortfolioHoldings.dart';
import '../Widgets/MarketTicker.dart';
import '../Widgets/MainHeader.dart';
import '../Widgets/MainSidebar.dart';

class MainScreen extends StatefulWidget {
  const MainScreen({super.key});
  @override
  State<MainScreen> createState() => _MainScreenState();
}

class _MainScreenState extends State<MainScreen> {
  static const bool _requireAuthorization = false;
  final _scroll = ScrollController();
  final _globalSearch = SearchController();
  final _holdingsKey = GlobalKey();
  final _resultKey = GlobalKey();
  final _scaffoldKey = GlobalKey<ScaffoldState>();
  bool _authorized = !_requireAuthorization;
  int _period = MainScreenData.initialPeriod;
  PeriodResult get _result => MainScreenData.result(_period);

  @override
  void initState() {
    super.initState();
    _authorized = !_requireAuthorization || CookieHelpers.HasToken();
    if (!_authorized) {
      WidgetsBinding.instance.addPostFrameCallback((_) {
        if (mounted)
          Navigator.pushNamedAndRemoveUntil(context, 'auth', (_) => false);
      });
    }
  }

  @override
  void dispose() {
    _scroll.dispose();
    _globalSearch.dispose();
    super.dispose();
  }

  void _logout() {
    CookieHelpers.RemoveToken();
    Navigator.pushNamedAndRemoveUntil(context, 'auth', (_) => false);
  }

  Future<void> _goTo(GlobalKey key) async {
    _scaffoldKey.currentState?.closeDrawer();
    final target = key.currentContext;
    if (target != null)
      await Scrollable.ensureVisible(
        target,
        duration: const Duration(milliseconds: 250),
        curve: Curves.easeOut,
      );
  }

  void _openGlobalSearch() {
    _scaffoldKey.currentState?.closeDrawer();
    _globalSearch.openView();
  }

  void _info(String title, String message) {
    showDialog<void>(
      context: context,
      builder: (context) => AlertDialog(
        backgroundColor: ColorsApp.surface,
        title: Text(title, style: finText(20, weight: FontWeight.w600)),
        content: SingleChildScrollView(
          child: Text(
            message,
            style: finText(14, color: ColorsApp.textWhiteGrey),
          ),
        ),
        actions: [
          TextButton(
            onPressed: () => Navigator.pop(context),
            child: const Text('Понятно'),
          ),
        ],
      ),
    );
  }

  void _export() {
    final r = _result;
    final rows = [
      'Портфель;Снимок;13.11.2026 18:00',
      'Инструмент;Тикер;Количество;Цена RUB;Стоимость RUB;Стоимость покупки RUB;Изменение цены %;Доля %',
      for (final p in MainScreenData.positions)
        '${p.name};${p.ticker};${p.quantity};${p.unitPrice};${p.value};${p.cost};${p.change.toStringAsFixed(6)};${p.share.toStringAsFixed(6)}',
      'Итого;;;;${MainScreenData.portfolioValue};${MainScreenData.invested};;100',
      '',
      'Период;${MainScreenData.periodRange(_period)}',
      'Изменение стоимости;${r.marketChange.toStringAsFixed(2)}',
      'Дивиденды;${r.dividends}',
      'Купоны;${r.coupons}',
      'Комиссии;${r.fees}',
      'Налоги;${r.taxes}',
      'Чистый результат;${r.net.toStringAsFixed(2)}',
      'Доходность %;${r.percent.toStringAsFixed(6)}',
    ];
    final blob = web.Blob(
      ['\uFEFF${rows.join('\r\n')}'.toJS].toJS,
      web.BlobPropertyBag(type: 'text/csv;charset=utf-8'),
    );
    final url = web.URL.createObjectURL(blob);
    final link = web.HTMLAnchorElement()
      ..href = url
      ..download = 'finintelligence-portfolio.csv';
    link.click();
    Future<void>.delayed(
      const Duration(seconds: 1),
      () => web.URL.revokeObjectURL(url),
    );
    ScaffoldMessenger.of(
      context,
    ).showSnackBar(const SnackBar(content: Text('CSV портфеля сохранён')));
  }

  @override
  Widget build(BuildContext context) {
    if (!_authorized)
      return const Scaffold(backgroundColor: ColorsApp.backgroundBlack);
    return Theme(
      data: ThemeData.dark().copyWith(
        brightness: Brightness.dark,
        colorScheme: const ColorScheme.dark(
          primary: ColorsApp.accentBlue,
          surface: ColorsApp.surface,
        ),
        dividerColor: ColorsApp.borderGrey,
        iconTheme: const IconThemeData(
          color: ColorsApp.textWhiteGrey,
          size: 20,
        ),
        textSelectionTheme: const TextSelectionThemeData(
          cursorColor: ColorsApp.accentBlue,
          selectionColor: Color(0x553ABDF8),
        ),
      ),
      child: CallbackShortcuts(
        bindings: {
          const SingleActivator(LogicalKeyboardKey.keyK, control: true):
              _openGlobalSearch,
          const SingleActivator(LogicalKeyboardKey.keyK, meta: true):
              _openGlobalSearch,
        },
        child: Scaffold(
          key: _scaffoldKey,
          backgroundColor: ColorsApp.backgroundBlack,
          drawer: Drawer(
            width: 244,
            backgroundColor: ColorsApp.backgroundBlack,
            child: _sidebar(false),
          ),
          body: LayoutBuilder(
            builder: (context, outer) {
              final mobile = outer.maxWidth < 760;
              return Row(
                children: [
                  if (!mobile)
                    SizedBox(
                      width: outer.maxWidth < 1280 ? 76 : 232,
                      child: _sidebar(outer.maxWidth < 1280),
                    ),
                  Expanded(
                    child: Column(
                      children: [
                        MainHeader(
                          mobile: mobile,
                          controller: _globalSearch,
                          onMenu: () => _scaffoldKey.currentState?.openDrawer(),
                          onExport: _export,
                        ),
                        Expanded(
                          child: Scrollbar(
                            controller: _scroll,
                            child: SingleChildScrollView(
                              controller: _scroll,
                              padding: EdgeInsets.all(mobile ? 16 : 24),
                              child: Center(
                                child: ConstrainedBox(
                                  constraints: const BoxConstraints(
                                    maxWidth: 1600,
                                  ),
                                  child: Column(
                                    crossAxisAlignment:
                                        CrossAxisAlignment.stretch,
                                    children: [
                                      PortfolioOverview(
                                        period: _period,
                                        onPeriodChanged: (value) =>
                                            setState(() => _period = value),
                                      ),
                                      const SizedBox(height: 16),
                                      FinancialResult(
                                        key: _resultKey,
                                        period: _period,
                                      ),
                                      const SizedBox(height: 20),
                                      LayoutBuilder(
                                        builder: (context, box) {
                                          final panels = [
                                            const AllocationPanel(),
                                            PayoutsPanel(showInfo: _info),
                                          ];
                                          if (box.maxWidth < 720) {
                                            return Column(
                                              children: [
                                                panels[0],
                                                const SizedBox(height: 16),
                                                panels[1],
                                              ],
                                            );
                                          }
                                          return Row(
                                            crossAxisAlignment:
                                                CrossAxisAlignment.start,
                                            children: [
                                              Expanded(child: panels[0]),
                                              const SizedBox(width: 16),
                                              Expanded(child: panels[1]),
                                            ],
                                          );
                                        },
                                      ),
                                      const SizedBox(height: 20),
                                      PortfolioHoldings(key: _holdingsKey),
                                      const SizedBox(height: 20),
                                      const MarketTicker(),
                                    ],
                                  ),
                                ),
                              ),
                            ),
                          ),
                        ),
                      ],
                    ),
                  ),
                ],
              );
            },
          ),
        ),
      ),
    );
  }

  Widget _sidebar(bool collapsed) => MainSidebar(
    collapsed: collapsed,
    onOverview: () {
      _scaffoldKey.currentState?.closeDrawer();
      _scroll.animateTo(
        0,
        duration: const Duration(milliseconds: 250),
        curve: Curves.easeOut,
      );
    },
    onHoldings: () => _goTo(_holdingsKey),
    onSearch: _openGlobalSearch,
    onResult: () => _goTo(_resultKey),
    onAbout: () => _info(
      'Портфель',
      'Снимок портфеля на 13 ноября 2026, 18:00. Выплаты не реинвестируются. Будущие выплаты показаны отдельно.',
    ),
    onLogout: _logout,
  );
}
