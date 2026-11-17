import 'package:flutter/material.dart';
import 'package:atlas/Constants/ColorsApp.dart';
import 'package:atlas/Components/FinUi.dart';
import 'package:atlas/Modules/Main/Data/MainScreenData.dart';

class PortfolioHoldings extends StatefulWidget {
  const PortfolioHoldings({super.key});
  @override
  State<PortfolioHoldings> createState() => _PortfolioHoldingsState();
}

class _PortfolioHoldingsState extends State<PortfolioHoldings> {
  final _search = TextEditingController();
  final _searchFocus = FocusNode();
  String _query = '';
  @override
  void dispose() {
    _search.dispose();
    _searchFocus.dispose();
    super.dispose();
  }

  @override
  Widget build(BuildContext context) {
    final positions = MainScreenData.positions
        .where(
          (p) => '${p.name} ${p.ticker} ${p.category}'.toLowerCase().contains(
            _query,
          ),
        )
        .toList();
    final share = positions.fold<double>(0, (s, p) => s + p.share);
    return FinPanel(
      child: Column(
        crossAxisAlignment: CrossAxisAlignment.start,
        children: [
          Wrap(
            spacing: 16,
            runSpacing: 8,
            crossAxisAlignment: WrapCrossAlignment.center,
            children: [
              Text(
                'Активы портфеля',
                style: finText(18, weight: FontWeight.w600),
              ),
              finTag(
                '${MainScreenData.positions.length} активов',
                ColorsApp.textBlue,
              ),
            ],
          ),
          const SizedBox(height: 14),
          TextField(
            controller: _search,
            focusNode: _searchFocus,
            onChanged: (v) => setState(() => _query = v.trim().toLowerCase()),
            style: finText(16),
            decoration: InputDecoration(
              hintText: 'Фильтр своего портфеля',
              hintStyle: finText(14, color: ColorsApp.hintGrey),
              prefixIcon: const Icon(Icons.search, size: 20),
              suffixIcon: _query.isEmpty
                  ? null
                  : IconButton(
                      onPressed: () {
                        _search.clear();
                        setState(() => _query = '');
                      },
                      tooltip: 'Сбросить поиск',
                      icon: const Icon(Icons.close),
                    ),
              border: OutlineInputBorder(
                borderRadius: BorderRadius.circular(5),
              ),
              enabledBorder: const OutlineInputBorder(
                borderSide: BorderSide(color: ColorsApp.borderGrey),
              ),
            ),
          ),
          const SizedBox(height: 12),
          if (positions.isEmpty)
            Padding(
              padding: const EdgeInsets.symmetric(vertical: 24),
              child: Column(
                crossAxisAlignment: CrossAxisAlignment.start,
                children: [
                  Text('Актив не найден в этом портфеле', style: finText(16)),
                  const SizedBox(height: 6),
                  Text(
                    'Попробуйте название, тикер или класс актива.',
                    style: finText(13, color: ColorsApp.hintGrey),
                  ),
                  TextButton(
                    onPressed: () {
                      _search.clear();
                      setState(() => _query = '');
                    },
                    child: const Text('Показать все активы'),
                  ),
                ],
              ),
            ),
          for (final p in positions)
            Semantics(
              button: true,
              explicitChildNodes: true,
              label: 'Открыть актив ${p.name}',
              child: Material(
                color: Colors.transparent,
                child: InkWell(
                  borderRadius: BorderRadius.circular(6),
                  onTap: () => Navigator.of(
                    context,
                  ).pushNamed('/asset/${Uri.encodeComponent(p.ticker)}'),
                  child: _PositionRow(position: p),
                ),
              ),
            ),
          const Divider(height: 24),
          Wrap(
            spacing: 24,
            runSpacing: 6,
            children: [
              Text(
                'Найдено: ${positions.length} из ${MainScreenData.positions.length}',
                style: finText(13, color: ColorsApp.hintGrey),
              ),
              Text(
                'Стоимость: ${finMoney(positions.fold<int>(0, (s, p) => s + p.value))} ₽',
                style: finText(13),
              ),
              Text(
                'Доля портфеля: ${MainScreenData.percent(share, digits: 1)}%',
                style: finText(13, color: ColorsApp.textWhiteGrey),
              ),
            ],
          ),
        ],
      ),
    );
  }
}

class _PositionRow extends StatelessWidget {
  const _PositionRow({required this.position});
  final PortfolioPosition position;
  @override
  Widget build(BuildContext context) {
    final p = position;
    return Padding(
      padding: const EdgeInsets.symmetric(vertical: 12),
      child: LayoutBuilder(
        builder: (context, box) => Column(
          children: [
            Row(
              crossAxisAlignment: CrossAxisAlignment.start,
              children: [
                Expanded(
                  child: Column(
                    crossAxisAlignment: CrossAxisAlignment.start,
                    children: [
                      Text(p.name, style: finText(15, weight: FontWeight.w500)),
                      const SizedBox(height: 4),
                      Text(
                        '${p.ticker} · ${p.quantity} ${p.category == 'Золото' ? 'г' : 'шт.'}',
                        style: finText(12, color: ColorsApp.hintGrey),
                      ),
                    ],
                  ),
                ),
                const SizedBox(width: 12),
                Column(
                  crossAxisAlignment: CrossAxisAlignment.end,
                  children: [
                    Text(
                      '${finMoney(p.value)} ₽',
                      style: finText(16, weight: FontWeight.w500),
                    ),
                    const SizedBox(height: 4),
                    Text(
                      '${MainScreenData.percent(p.share, digits: 1)}% портфеля',
                      style: finText(12, color: ColorsApp.hintGrey),
                    ),
                  ],
                ),
              ],
            ),
            const SizedBox(height: 10),
            Row(
              children: [
                Expanded(
                  child: Text(
                    'Изменение цены с покупки',
                    style: finText(12, color: ColorsApp.hintGrey),
                  ),
                ),
                Text(
                  MainScreenData.signedPercent(p.change),
                  style: finText(13, color: finResultColor(p.change)),
                ),
              ],
            ),
            const SizedBox(height: 8),
            Semantics(
              label:
                  'Доля ${MainScreenData.percent(p.share, digits: 1)} процента',
              child: LinearProgressIndicator(
                value: p.share / 100,
                minHeight: 3,
                color: p.color,
                backgroundColor: ColorsApp.borderGrey,
              ),
            ),
          ],
        ),
      ),
    );
  }
}
