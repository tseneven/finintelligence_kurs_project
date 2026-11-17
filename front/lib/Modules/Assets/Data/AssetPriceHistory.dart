import 'dart:math' as math;
import 'package:atlas/Modules/Assets/Data/AssetRepository.dart';
import 'package:atlas/Modules/Main/Data/MainScreenData.dart';

class AssetPriceHistory {
  static double valueAt(AssetInstrument asset, DateTime date) {
    final seed =
        asset.id.codeUnits.fold<int>(0, (s, c) => s * 31 + c) & 0x7fffffff;
    final days =
        MainScreenData.asOf.difference(date).inMilliseconds /
        Duration.millisecondsPerDay;
    final opening = asset.price / (1 + asset.dayChangePercent / 100);
    if (days <= 1 / 3) {
      final t = (1 - days * 3).clamp(0.0, 1.0);
      return opening +
          (asset.price - opening) * t +
          asset.price * 0.018 * t * (1 - t) * math.sin(t * (5 + seed % 7));
    }
    final x = days - 1 / 3;
    final amplitude = 0.025 + seed % 11 / 200;
    final trend = (seed % 17 - 8) / 45;
    return opening *
        (1 -
            trend * x / 700 +
            amplitude * math.sin(x / (6 + seed % 13)) +
            amplitude / 2 * math.sin(x / (19 + seed % 23)));
  }

  static List<ChartPoint> points(AssetInstrument asset, int period) {
    final duration = switch (period) {
      0 => const Duration(hours: 8),
      1 => const Duration(days: 7),
      2 => const Duration(days: 30),
      3 => const Duration(days: 90),
      4 => const Duration(days: 365),
      _ => const Duration(days: 700),
    };
    final end = MainScreenData.asOf;
    return [
      for (var i = 0; i <= 48; i++)
        ChartPoint(
          end.subtract(
            Duration(
              milliseconds: (duration.inMilliseconds * (1 - i / 48)).round(),
            ),
          ),
          valueAt(
            asset,
            end.subtract(
              Duration(
                milliseconds: (duration.inMilliseconds * (1 - i / 48)).round(),
              ),
            ),
          ),
        ),
    ];
  }
}
