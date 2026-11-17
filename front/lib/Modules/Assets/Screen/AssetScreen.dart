import 'package:atlas/Components/GlobalAssetSearch.dart';
import 'package:atlas/Components/FinLabel.dart';
import 'package:atlas/Modules/Assets/Widgets/AssetPriceChart.dart';
import 'package:atlas/Constants/ColorsApp.dart';
import 'package:atlas/Modules/Assets/Data/AssetRepository.dart';
import 'package:atlas/Modules/Main/Data/MainScreenData.dart';
import 'package:flutter/material.dart';
import 'package:google_fonts/google_fonts.dart';

TextStyle _text(
  double size, {
  Color? color,
  FontWeight weight = FontWeight.w400,
}) => GoogleFonts.inter(
  fontSize: size,
  color: color ?? ColorsApp.textWhite,
  fontWeight: weight,
  height: 1.4,
);

class AssetScreen extends StatefulWidget {
  const AssetScreen({
    super.key,
    required this.id,
    this.repository = const LocalAssetRepository(),
  });
  final String id;
  final AssetRepository repository;
  @override
  State<AssetScreen> createState() => _AssetScreenState();
}

class _AssetScreenState extends State<AssetScreen> {
  late Future<AssetInstrument?> _asset = widget.repository.find(widget.id);
  void _back() {
    final navigator = Navigator.of(context);
    var reachedPortfolio = false;
    navigator.popUntil((route) {
      reachedPortfolio = route.settings.name == 'main';
      return reachedPortfolio || route.isFirst;
    });
    if (!reachedPortfolio) navigator.pushReplacementNamed('main');
  }

  @override
  Widget build(BuildContext context) => Theme(
    data: ThemeData.dark().copyWith(
      scaffoldBackgroundColor: ColorsApp.backgroundBlack,
      colorScheme: const ColorScheme.dark(
        primary: ColorsApp.accentBlue,
        surface: ColorsApp.surface,
      ),
      dividerColor: ColorsApp.borderGrey,
    ),
    child: Scaffold(
      backgroundColor: ColorsApp.backgroundBlack,
      body: SafeArea(
        child: LayoutBuilder(
          builder: (context, box) {
            final mobile = box.maxWidth < 760;
            return Column(
              children: [
                Container(
                  padding: EdgeInsets.symmetric(
                    horizontal: mobile ? 12 : 32,
                    vertical: 16,
                  ),
                  decoration: const BoxDecoration(
                    border: Border(
                      bottom: BorderSide(color: ColorsApp.borderGrey),
                    ),
                  ),
                  child: Row(
                    children: [
                      IconButton(
                        onPressed: _back,
                        tooltip: 'Назад к портфелю',
                        icon: const Icon(
                          Icons.arrow_back,
                          color: ColorsApp.textWhite,
                        ),
                      ),
                      const SizedBox(width: 8),
                      Expanded(
                        child: const Align(
                          alignment: Alignment.centerLeft,
                          child: FinLabel(),
                        ),
                      ),
                      GlobalAssetSearch(
                        compact: mobile,
                        repository: widget.repository,
                      ),
                    ],
                  ),
                ),
                Expanded(
                  child: SingleChildScrollView(
                    padding: EdgeInsets.all(mobile ? 16 : 32),
                    child: Center(
                      child: ConstrainedBox(
                        constraints: const BoxConstraints(maxWidth: 1100),
                        child: FutureBuilder<AssetInstrument?>(
                          future: _asset,
                          builder: (context, snapshot) {
                            if (snapshot.connectionState !=
                                ConnectionState.done) {
                              return const Padding(
                                padding: EdgeInsets.all(48),
                                child: CircularProgressIndicator(),
                              );
                            }
                            if (snapshot.hasError)
                              return _AssetPanel(
                                child: Column(
                                  children: [
                                    Text(
                                      'Не удалось загрузить актив',
                                      style: _text(20),
                                    ),
                                    TextButton(
                                      onPressed: () => setState(
                                        () => _asset = widget.repository.find(
                                          widget.id,
                                        ),
                                      ),
                                      child: const Text('Повторить'),
                                    ),
                                  ],
                                ),
                              );
                            final asset = snapshot.data;
                            if (asset == null)
                              return _AssetPanel(
                                child: Column(
                                  children: [
                                    Text('Актив не найден', style: _text(22)),
                                    const SizedBox(height: 8),
                                    Text(
                                      'Проверьте инструмент через глобальный поиск.',
                                      style: _text(
                                        14,
                                        color: ColorsApp.hintGrey,
                                      ),
                                    ),
                                    TextButton(
                                      onPressed: _back,
                                      child: const Text('Вернуться к портфелю'),
                                    ),
                                  ],
                                ),
                              );
                            return _content(asset, mobile);
                          },
                        ),
                      ),
                    ),
                  ),
                ),
              ],
            );
          },
        ),
      ),
    ),
  );
  Widget _content(AssetInstrument a, bool mobile) {
    final changeColor = a.dayChangePercent < 0
        ? ColorsApp.negative
        : ColorsApp.green;
    return Column(
      crossAxisAlignment: CrossAxisAlignment.stretch,
      children: [
        Wrap(
          crossAxisAlignment: WrapCrossAlignment.center,
          spacing: 12,
          runSpacing: 8,
          children: [
            Text(
              a.name,
              style: _text(mobile ? 28 : 34, weight: FontWeight.w600),
            ),
            _badge(a.ticker, ColorsApp.textBlue),
            _badge(a.kindLabel, ColorsApp.textWhiteGrey),
          ],
        ),
        const SizedBox(height: 8),
        Text(
          '13 ноября 2026, 18:00',
          style: _text(12, color: ColorsApp.hintGrey),
        ),
        const SizedBox(height: 24),
        _AssetPanel(
          child: Column(
            crossAxisAlignment: CrossAxisAlignment.start,
            children: [
              Text(
                'Текущая котировка',
                style: _text(14, color: ColorsApp.textWhiteGrey),
              ),
              const SizedBox(height: 8),
              Text(
                '${MainScreenData.percent(a.price)} ${a.currency}',
                style: _text(mobile ? 40 : 52, weight: FontWeight.w600),
              ),
              const SizedBox(height: 12),
              Wrap(
                spacing: 10,
                runSpacing: 6,
                crossAxisAlignment: WrapCrossAlignment.center,
                children: [
                  _badge(
                    MainScreenData.signedPercent(a.dayChangePercent),
                    changeColor,
                  ),
                  Text(
                    'изменение цены за день',
                    style: _text(13, color: ColorsApp.hintGrey),
                  ),
                ],
              ),
              const SizedBox(height: 20),
              Text(
                'Цена за 1 ${a.unit}',
                style: _text(13, color: ColorsApp.textWhiteGrey),
              ),
              AssetPriceChart(key: ValueKey(a.id), asset: a),
            ],
          ),
        ),
        const SizedBox(height: 20),
        LayoutBuilder(
          builder: (context, box) {
            final cards = [
              _metric(
                'Стоимость позиции',
                '${MainScreenData.money(a.positionValue)} ${a.currency}',
                a.quantity == 0
                    ? 'Актив пока не входит в ваш портфель'
                    : 'Котировка × количество в портфеле',
              ),
              _metric(
                'Количество в портфеле',
                '${a.quantity} ${a.unit}',
                a.quantity == 0
                    ? 'Нет открытой позиции'
                    : 'Принадлежащие вам единицы актива',
              ),
            ];
            return box.maxWidth < 600
                ? Column(
                    children: [cards[0], const SizedBox(height: 16), cards[1]],
                  )
                : Row(
                    crossAxisAlignment: CrossAxisAlignment.start,
                    children: [
                      Expanded(child: cards[0]),
                      const SizedBox(width: 20),
                      Expanded(child: cards[1]),
                    ],
                  );
          },
        ),
        const SizedBox(height: 20),
        _AssetPanel(
          child: Column(
            crossAxisAlignment: CrossAxisAlignment.start,
            children: [
              Row(
                children: [
                  const Icon(
                    Icons.payments_outlined,
                    color: ColorsApp.textBlue,
                    size: 22,
                  ),
                  const SizedBox(width: 10),
                  Expanded(
                    child: Text(
                      a.yieldLabel,
                      style: _text(17, weight: FontWeight.w500),
                    ),
                  ),
                ],
              ),
              const SizedBox(height: 16),
              Wrap(
                crossAxisAlignment: WrapCrossAlignment.end,
                spacing: 10,
                children: [
                  Text(
                    '${MainScreenData.percent(a.payoutYield, digits: a.payoutYield == a.payoutYield.roundToDouble() ? 0 : 2)}%',
                    style: _text(
                      36,
                      color: ColorsApp.textBlue,
                      weight: FontWeight.w600,
                    ),
                  ),
                  Padding(
                    padding: const EdgeInsets.only(bottom: 6),
                    child: Text(
                      'годовых',
                      style: _text(14, color: ColorsApp.textWhiteGrey),
                    ),
                  ),
                ],
              ),
              const SizedBox(height: 12),
              Text(switch (a.kind) {
                AssetKind.stock =>
                  'Оценка годовых дивидендов относительно текущей цены акции. Будущие выплаты не гарантированы.',
                AssetKind.bond =>
                  'Оценка годовых купонов относительно текущей цены облигации. Это не доходность к погашению.',
                AssetKind.other =>
                  'Для этого типа актива дивиденды и купоны не предусмотрены.',
              }, style: _text(14, color: ColorsApp.textWhiteGrey)),
              const SizedBox(height: 14),
              Text(
                'Доходность выплат показана отдельно от изменения рыночной цены.',
                style: _text(12, color: ColorsApp.hintGrey),
              ),
            ],
          ),
        ),
      ],
    );
  }

  Widget _metric(String label, String value, String note) => _AssetPanel(
    child: Column(
      crossAxisAlignment: CrossAxisAlignment.start,
      children: [
        Text(label, style: _text(14, color: ColorsApp.textWhiteGrey)),
        const SizedBox(height: 12),
        Text(value, style: _text(28, weight: FontWeight.w600)),
        const SizedBox(height: 8),
        Text(note, style: _text(12, color: ColorsApp.hintGrey)),
      ],
    ),
  );
}

Widget _badge(String label, Color color) => Container(
  padding: const EdgeInsets.symmetric(horizontal: 9, vertical: 4),
  decoration: BoxDecoration(
    color: color.withValues(alpha: 0.1),
    borderRadius: BorderRadius.circular(4),
  ),
  child: Text(label, style: _text(12, color: color)),
);

class _AssetPanel extends StatelessWidget {
  const _AssetPanel({required this.child});
  final Widget child;
  @override
  Widget build(BuildContext context) => Container(
    width: double.infinity,
    padding: const EdgeInsets.all(24),
    decoration: BoxDecoration(
      color: ColorsApp.surface,
      border: Border.all(color: ColorsApp.borderGrey),
      borderRadius: BorderRadius.circular(6),
    ),
    child: child,
  );
}
