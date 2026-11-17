import 'package:flutter/material.dart';
import 'package:atlas/Constants/ColorsApp.dart';
import 'package:atlas/Components/FinUi.dart';
import 'package:atlas/Modules/Main/Data/MainScreenData.dart';
import 'dart:math' as math;
import 'package:flutter/services.dart';

class PriceHistoryChart extends StatefulWidget {
  const PriceHistoryChart({
    super.key,
    required this.points,
    required this.intraday,
    this.showYear = false,
    this.decimals = 0,
    this.currency = '₽',
    this.description = 'График стоимости активов',
  });
  final List<ChartPoint> points;
  final bool intraday, showYear;
  final int decimals;
  final String currency, description;
  @override
  State<PriceHistoryChart> createState() => _PortfolioChartState();
}

class _PortfolioChartState extends State<PriceHistoryChart> {
  int? _selected;
  late final _points = widget.points;
  late final _values = _normalized();
  List<double> _normalized() {
    final low = _points.map((p) => p.value).reduce(math.min);
    final high = _points.map((p) => p.value).reduce(math.max);
    return [
      for (final p in _points)
        0.1 + (p.value - low) / math.max(high - low, 0.0001) * 0.8,
    ];
  }

  String _value(num value) => widget.decimals == 0
      ? finMoney(value)
      : MainScreenData.percent(value, digits: widget.decimals);
  String _date(int index) =>
      '${MainScreenData.dateLabel(_points[index].date, year: true)} · ${MainScreenData.timeLabel(_points[index].date)}';
  String _axis(double f) {
    final d = _points.first.date.add(
      Duration(
        milliseconds:
            (_points.last.date.difference(_points.first.date).inMilliseconds *
                    f)
                .round(),
      ),
    );
    return widget.intraday
        ? MainScreenData.timeLabel(d)
        : MainScreenData.dateLabel(d, year: widget.showYear);
  }

  late final _xs = [
    for (final p in _points)
      p.date.difference(_points.first.date).inMilliseconds /
          _points.last.date.difference(_points.first.date).inMilliseconds,
  ];
  void _select(double x, double width) {
    final fraction = (x / width).clamp(0.0, 1.0);
    var nearest = 0;
    for (var i = 1; i < _xs.length; i++) {
      if ((_xs[i] - fraction).abs() < (_xs[nearest] - fraction).abs())
        nearest = i;
    }
    setState(() => _selected = nearest);
  }

  @override
  Widget build(BuildContext context) => LayoutBuilder(
    builder: (context, box) {
      final index = _selected;
      return Focus(
        onKeyEvent: (node, event) {
          if (event is KeyDownEvent &&
              (event.logicalKey == LogicalKeyboardKey.arrowLeft ||
                  event.logicalKey == LogicalKeyboardKey.arrowRight)) {
            final step = event.logicalKey == LogicalKeyboardKey.arrowRight
                ? 1
                : -1;
            setState(
              () => _selected = ((_selected ?? 0) + step).clamp(
                0,
                _points.length - 1,
              ),
            );
            return KeyEventResult.handled;
          }
          return KeyEventResult.ignored;
        },
        child: Semantics(
          label:
              '${widget.description}. Начало ${_value(_points.first.value)} ${widget.currency}, конец ${_value(_points.last.value)} ${widget.currency}. Используйте стрелки для выбора точки.',
          liveRegion: index != null,
          value: index == null
              ? null
              : '${_date(index)}, ${_value(_points[index].value)} ${widget.currency}',
          child: Column(
            children: [
              Expanded(
                child: MouseRegion(
                  onHover: (e) => _select(e.localPosition.dx, box.maxWidth),
                  onExit: (_) => setState(() => _selected = null),
                  child: GestureDetector(
                    onTapDown: (e) => _select(e.localPosition.dx, box.maxWidth),
                    onHorizontalDragUpdate: (e) =>
                        _select(e.localPosition.dx, box.maxWidth),
                    child: Stack(
                      children: [
                        Positioned.fill(
                          child: CustomPaint(
                            painter: _PortfolioPainter(_values, _xs, index),
                          ),
                        ),
                        if (index != null)
                          Positioned(
                            left: (_xs[index] * box.maxWidth - 100).clamp(
                              0.0,
                              math.max(0.0, box.maxWidth - 220),
                            ),
                            top: 0,
                            child: Container(
                              width: math.min(220, box.maxWidth),
                              padding: const EdgeInsets.all(10),
                              decoration: BoxDecoration(
                                color: ColorsApp.chartTooltip,
                                borderRadius: BorderRadius.circular(5),
                              ),
                              child: Column(
                                crossAxisAlignment: CrossAxisAlignment.start,
                                children: [
                                  Text(
                                    _date(index),
                                    style: finText(
                                      11,
                                      color: ColorsApp.textWhiteGrey,
                                    ),
                                  ),
                                  Text(
                                    '${_value(_points[index].value)} ${widget.currency}',
                                    style: finText(
                                      15,
                                      color: ColorsApp.textBlue,
                                    ),
                                  ),
                                ],
                              ),
                            ),
                          ),
                      ],
                    ),
                  ),
                ),
              ),
              const SizedBox(height: 12),
              Row(
                mainAxisAlignment: MainAxisAlignment.spaceBetween,
                children: [
                  for (final f in [0.0, 0.5, 1.0])
                    Text(
                      _axis(f),
                      style: finText(11, color: ColorsApp.hintGrey),
                    ),
                ],
              ),
              const SizedBox(height: 6),
              Text(
                'Начало ${_value(_points.first.value)} ${widget.currency} · сейчас ${_value(_points.last.value)} ${widget.currency}',
                style: finText(11, color: ColorsApp.hintGrey),
              ),
            ],
          ),
        ),
      );
    },
  );
}

class _PortfolioPainter extends CustomPainter {
  const _PortfolioPainter(this.values, this.xs, this.selected);
  final List<double> values, xs;
  final int? selected;
  @override
  void paint(Canvas canvas, Size size) {
    final grid = Paint()
      ..color = ColorsApp.borderGrey.withValues(alpha: 0.35)
      ..strokeWidth = 1;
    for (var row = 1; row < 5; row++) {
      canvas.drawLine(
        Offset(0, size.height * row / 5),
        Offset(size.width, size.height * row / 5),
        grid,
      );
    }
    final points = [
      for (var i = 0; i < values.length; i++)
        Offset(size.width * xs[i], size.height * (1 - values[i])),
    ];
    final line = Path()..moveTo(points.first.dx, points.first.dy);
    for (final p in points.skip(1)) {
      line.lineTo(p.dx, p.dy);
    }
    final fill = Path.from(line)
      ..lineTo(size.width, size.height)
      ..lineTo(0, size.height)
      ..close();
    canvas.drawPath(
      fill,
      Paint()
        ..shader = LinearGradient(
          begin: Alignment.topCenter,
          end: Alignment.bottomCenter,
          colors: [
            ColorsApp.accentBlue.withValues(alpha: 0.16),
            ColorsApp.accentBlue.withValues(alpha: 0.01),
          ],
        ).createShader(Offset.zero & size),
    );
    canvas.drawPath(
      line,
      Paint()
        ..style = PaintingStyle.stroke
        ..strokeWidth = 2
        ..color = ColorsApp.accentBlue,
    );
    if (selected != null) {
      final p = points[selected!];
      canvas.drawLine(
        Offset(p.dx, 0),
        Offset(p.dx, size.height),
        Paint()
          ..color = ColorsApp.hintGrey
          ..strokeWidth = 1,
      );
      canvas.drawCircle(p, 4, Paint()..color = ColorsApp.textBlue);
    }
  }

  @override
  bool shouldRepaint(covariant _PortfolioPainter old) =>
      old.values != values || old.selected != selected;
}
