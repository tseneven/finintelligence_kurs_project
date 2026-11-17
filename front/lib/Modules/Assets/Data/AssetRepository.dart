import 'package:atlas/Modules/Main/Data/MainScreenData.dart';

enum AssetKind { stock, bond, other }

class AssetInstrument {
  const AssetInstrument({
    required this.id,
    required this.name,
    required this.ticker,
    required this.kind,
    required this.price,
    this.currency = '₽',
    this.unit = 'шт.',
    this.annualPayoutYield = 0,
    this.dayChangePercent = 0,
  });
  final String id, name, ticker, currency, unit;
  final AssetKind kind;
  final double price, annualPayoutYield, dayChangePercent;
  String get kindLabel => switch (kind) {
    AssetKind.stock => 'Акция',
    AssetKind.bond => 'Облигация',
    AssetKind.other => 'Другой актив',
  };
  String get yieldLabel => switch (kind) {
    AssetKind.stock => 'Дивидендная доходность',
    AssetKind.bond => 'Купонная доходность',
    AssetKind.other => 'Доходность выплат',
  };
  double get payoutYield => kind == AssetKind.other ? 0 : annualPayoutYield;
  PortfolioPosition? get position {
    for (final p in MainScreenData.positions) {
      if (p.ticker == ticker) return p;
    }
    return null;
  }

  int get quantity => position?.quantity ?? 0;
  double get positionValue => price * quantity;
}

abstract class AssetRepository {
  Future<List<AssetInstrument>> search(String query);
  Future<AssetInstrument?> find(String id);
}

class LocalAssetRepository implements AssetRepository {
  const LocalAssetRepository();
  static const instruments = [
    AssetInstrument(
      id: 'SBER',
      name: 'Сбербанк',
      ticker: 'SBER',
      kind: AssetKind.stock,
      price: 264.12,
      annualPayoutYield: 12,
      dayChangePercent: 1.24,
    ),
    AssetInstrument(
      id: 'LKOH',
      name: 'Лукойл',
      ticker: 'LKOH',
      kind: AssetKind.stock,
      price: 6942,
      annualPayoutYield: 10.5,
      dayChangePercent: -0.31,
    ),
    AssetInstrument(
      id: 'TRNFP',
      name: 'Транснефть',
      ticker: 'TRNFP',
      kind: AssetKind.stock,
      price: 1873.76,
      annualPayoutYield: 11.2,
      dayChangePercent: 0.48,
    ),
    AssetInstrument(
      id: 'SU26238',
      name: 'ОФЗ 26238',
      ticker: 'SU26238',
      kind: AssetKind.bond,
      price: 998.85,
      annualPayoutYield: 7.5,
      dayChangePercent: -0.12,
    ),
    AssetInstrument(
      id: 'RZD',
      name: 'РЖД',
      ticker: 'RZD',
      kind: AssetKind.bond,
      price: 1005,
      annualPayoutYield: 9.2,
    ),
    AssetInstrument(
      id: 'GOLD',
      name: 'Золото',
      ticker: 'GOLD',
      kind: AssetKind.other,
      price: 4994.4,
      unit: 'г',
      dayChangePercent: 0.18,
    ),
    AssetInstrument(
      id: 'GAZP',
      name: 'Газпром',
      ticker: 'GAZP',
      kind: AssetKind.stock,
      price: 132.56,
      annualPayoutYield: 0,
      dayChangePercent: -0.63,
    ),
    AssetInstrument(
      id: 'YDEX',
      name: 'Яндекс',
      ticker: 'YDEX',
      kind: AssetKind.stock,
      price: 4120,
      annualPayoutYield: 2.4,
      dayChangePercent: 0.82,
    ),
    AssetInstrument(
      id: 'USD',
      name: 'Доллар США',
      ticker: 'USD',
      kind: AssetKind.other,
      price: 96.32,
      unit: 'ед.',
      dayChangePercent: -0.18,
    ),
  ];
  @override
  Future<List<AssetInstrument>> search(String query) async {
    final term = query.trim().toLowerCase();
    if (term.isEmpty) return [];
    final result = instruments
        .where((a) => '${a.name} ${a.ticker}'.toLowerCase().contains(term))
        .toList();
    result.sort(
      (a, b) => (a.ticker.toLowerCase() == term ? 0 : 1).compareTo(
        b.ticker.toLowerCase() == term ? 0 : 1,
      ),
    );
    return result;
  }

  @override
  Future<AssetInstrument?> find(String id) async {
    for (final a in instruments) {
      if (a.id.toLowerCase() == id.toLowerCase()) return a;
    }
    return null;
  }
}
