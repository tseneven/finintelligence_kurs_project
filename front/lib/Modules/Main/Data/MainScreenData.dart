import 'dart:math' as math;
import 'package:atlas/Constants/ColorsApp.dart';
import 'package:flutter/material.dart';

class MainScreenData {
  static final asOf = DateTime(2026, 11, 13, 18);
  static final openedAt = DateTime(2025, 1, 13, 10);
  static const periods = ['1Д', '1Н', '1М', '3М', '1Г', 'Всё'];
  static const periodNames = [
    'За день',
    'За неделю',
    'За месяц',
    'За 3 месяца',
    'За год',
    'За всё время',
  ];
  static const initialPeriod = 2;
  static const positions = [
    PortfolioPosition(
      'Сбербанк',
      'SBER',
      'Акции',
      100,
      264.12,
      24444,
      ColorsApp.accentBlue,
    ),
    PortfolioPosition(
      'Лукойл',
      'LKOH',
      'Акции',
      26,
      6942,
      175000,
      ColorsApp.textBlue,
    ),
    PortfolioPosition(
      'Транснефть',
      'TRNFP',
      'Акции',
      100,
      1873.76,
      185000,
      ColorsApp.accentBlue,
    ),
    PortfolioPosition(
      'ОФЗ 26238',
      'SU26238',
      'Облигации',
      160,
      998.85,
      160500,
      ColorsApp.purple,
    ),
    PortfolioPosition(
      'РЖД',
      'RZD',
      'Облигации',
      120,
      1005,
      119950,
      ColorsApp.purple,
    ),
    PortfolioPosition(
      'Золото',
      'GOLD',
      'Золото',
      25,
      4994.4,
      120000,
      ColorsApp.yellow,
    ),
  ];
  static int get portfolioValue => positions.fold(0, (s, p) => s + p.value);
  static int get invested => positions.fold(0, (s, p) => s + p.cost);
  static List<({String name, int value, double share, Color color})>
  get allocations => [
    for (final c in [
      (name: 'Акции', color: ColorsApp.accentBlue),
      (name: 'Облигации', color: ColorsApp.purple),
      (name: 'Золото', color: ColorsApp.yellow),
    ])
      (
        name: c.name,
        value: positions
            .where((p) => p.category == c.name)
            .fold<int>(0, (s, p) => s + p.value),
        share:
            positions
                .where((p) => p.category == c.name)
                .fold<int>(0, (s, p) => s + p.value) /
            portfolioValue *
            100,
        color: c.color,
      ),
  ];
  static final _history = <({DateTime date, int value})>[
    (date: openedAt, value: invested),
    (date: DateTime(2025, 11, 13, 18), value: 745996),
    (date: DateTime(2026, 3, 1, 18), value: 781996),
    (date: DateTime(2026, 6, 1, 18), value: 736996),
    (date: DateTime(2026, 8, 13, 18), value: 761996),
    (date: DateTime(2026, 10, 13, 18), value: 771116),
    (date: DateTime(2026, 11, 6, 18), value: 783096),
    (date: DateTime(2026, 11, 13, 10), value: 795276),
    (date: DateTime(2026, 11, 13, 13), value: 792796),
    (date: DateTime(2026, 11, 13, 16), value: 797896),
    (date: asOf, value: portfolioValue),
  ];
  static final _cash =
      <({DateTime date, int dividends, int coupons, int fees, int taxes})>[
        (date: openedAt, dividends: 0, coupons: 0, fees: 3210, taxes: 0),
        (
          date: DateTime(2025, 6, 20),
          dividends: 3000,
          coupons: 4200,
          fees: 0,
          taxes: 936,
        ),
        (
          date: DateTime(2025, 12, 20),
          dividends: 3250,
          coupons: 4300,
          fees: 0,
          taxes: 981,
        ),
        (
          date: DateTime(2026, 3, 10),
          dividends: 3000,
          coupons: 4400,
          fees: 0,
          taxes: 962,
        ),
        (
          date: DateTime(2026, 6, 15),
          dividends: 5000,
          coupons: 4500,
          fees: 0,
          taxes: 1235,
        ),
        (
          date: DateTime(2026, 9, 20),
          dividends: 4200,
          coupons: 4600,
          fees: 0,
          taxes: 1144,
        ),
        (
          date: DateTime(2026, 11, 10),
          dividends: 0,
          coupons: 4840,
          fees: 0,
          taxes: 612,
        ),
      ];
  static DateTime periodStart(int period) => switch (period) {
    0 => DateTime(2026, 11, 13, 10),
    1 => DateTime(2026, 11, 6, 18),
    2 => DateTime(2026, 10, 13, 18),
    3 => DateTime(2026, 8, 13, 18),
    4 => DateTime(2025, 11, 13, 18),
    _ => openedAt,
  };
  static double valueAt(DateTime date) {
    for (var i = 1; i < _history.length; i++) {
      final right = _history[i], left = _history[i - 1];
      if (!date.isAfter(right.date)) {
        final t =
            date.difference(left.date).inMilliseconds /
            right.date.difference(left.date).inMilliseconds;
        return left.value + (right.value - left.value) * t;
      }
    }
    return portfolioValue.toDouble();
  }

  static PeriodResult result(int period) {
    final start = periodStart(period);
    var dividends = 0, coupons = 0, fees = 0, taxes = 0;
    for (final c in _cash) {
      if ((c.date.isAfter(start) || (period == 5 && c.date == start)) &&
          !c.date.isAfter(asOf)) {
        dividends += c.dividends;
        coupons += c.coupons;
        fees += c.fees;
        taxes += c.taxes;
      }
    }
    return PeriodResult(
      startValue: valueAt(start),
      endValue: portfolioValue.toDouble(),
      dividends: dividends,
      coupons: coupons,
      fees: fees,
      taxes: taxes,
    );
  }

  static List<ChartPoint> chartPoints(int period) {
    final start = periodStart(period);
    final dates = <DateTime>{
      start,
      asOf,
      for (final p in _history)
        if (p.date.isAfter(start)) p.date,
      for (var i = 1; i < 24; i++)
        start.add(
          Duration(
            milliseconds: (asOf.difference(start).inMilliseconds * i / 24)
                .round(),
          ),
        ),
    }.toList()..sort();
    return [for (final d in dates) ChartPoint(d, valueAt(d))];
  }

  static List<double> chartSeries(int period) {
    final values = chartPoints(period).map((p) => p.value).toList();
    final low = values.reduce(math.min), high = values.reduce(math.max);
    return [
      for (final v in values) 0.1 + (v - low) / math.max(high - low, 1) * 0.8,
    ];
  }

  static const _months = [
    'янв.',
    'фев.',
    'мар.',
    'апр.',
    'мая',
    'июн.',
    'июл.',
    'авг.',
    'сен.',
    'окт.',
    'ноя.',
    'дек.',
  ];
  static String dateLabel(DateTime d, {bool year = false}) =>
      '${d.day} ${_months[d.month - 1]}${year ? ' ${d.year}' : ''}';
  static String timeLabel(DateTime d) =>
      '${d.hour.toString().padLeft(2, '0')}:${d.minute.toString().padLeft(2, '0')}';
  static String chartDate(int period, int index) {
    final d = chartPoints(period)[index].date;
    return '${dateLabel(d, year: true)} · ${timeLabel(d)}';
  }

  static String axisLabel(int period, double fraction) {
    final start = periodStart(period);
    final d = start.add(
      Duration(
        milliseconds: (asOf.difference(start).inMilliseconds * fraction)
            .round(),
      ),
    );
    return period == 0 ? timeLabel(d) : dateLabel(d, year: period >= 4);
  }

  static String periodRange(int period) =>
      '${dateLabel(periodStart(period), year: true)} — ${dateLabel(asOf, year: true)}';
  static const payouts = [
    (
      code: 'СБ',
      name: 'Сбербанк',
      kind: 'Дивиденды',
      day: 16,
      amount: 3600,
      color: ColorsApp.textBlue,
    ),
    (
      code: 'ТН',
      name: 'Транснефть',
      kind: 'Дивиденды',
      day: 21,
      amount: 2850,
      color: ColorsApp.green,
    ),
    (
      code: 'ОФ',
      name: 'ОФЗ 26238',
      kind: 'Купон',
      day: 25,
      amount: 1180,
      color: ColorsApp.purple,
    ),
  ];
  static int get totalPayouts => payouts.fold(0, (s, p) => s + p.amount);
  static String get payoutCalendar =>
      '${payouts.map((p) => '${p.day} ноября — ${p.name}: ${money(p.amount)} ₽').join('\n')}\n\nПрогноз до удержания налогов. Эти выплаты ещё не входят в финансовый результат.';
  static const marketQuotes = [
    ('IMOEX', '2 748,50', '+0,42%'),
    ('SBER', '264,12 ₽', '+1,24%'),
    ('LKOH', '6 942,00 ₽', '−0,31%'),
    ('GOLD', '4 994,40 ₽', '+0,18%'),
  ];
  static String money(num value) => value.round().toString().replaceAllMapped(
    RegExp(r'(\d)(?=(\d{3})+(?!\d))'),
    (m) => '${m[1]} ',
  );
  static String percent(num value, {int digits = 2}) =>
      value.toStringAsFixed(digits).replaceAll('.', ',');
  static String signedMoney(num value) =>
      '${value < 0 ? '−' : '+'}${money(value.abs())}';
  static String signedPercent(num value) =>
      '${value < 0 ? '−' : '+'}${percent(value.abs())}%';
}

class PortfolioPosition {
  const PortfolioPosition(
    this.name,
    this.ticker,
    this.category,
    this.quantity,
    this.unitPrice,
    this.cost,
    this.color,
  );
  final String name, ticker, category;
  final int quantity, cost;
  final double unitPrice;
  final Color color;
  int get value => (quantity * unitPrice).round();
  double get share => value / MainScreenData.portfolioValue * 100;
  double get change => (value - cost) / cost * 100;
}

class PeriodResult {
  const PeriodResult({
    required this.startValue,
    required this.endValue,
    required this.dividends,
    required this.coupons,
    required this.fees,
    required this.taxes,
  });
  final double startValue, endValue;
  final int dividends, coupons, fees, taxes;
  double get marketChange => endValue - startValue;
  double get net => marketChange + dividends + coupons - fees - taxes;
  double get percent => net / startValue * 100;
}

class ChartPoint {
  const ChartPoint(this.date, this.value);
  final DateTime date;
  final double value;
}
