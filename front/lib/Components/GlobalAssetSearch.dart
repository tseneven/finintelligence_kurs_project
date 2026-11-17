import 'package:atlas/Constants/ColorsApp.dart';
import 'package:atlas/Modules/Assets/Data/AssetRepository.dart';
import 'package:atlas/Modules/Main/Data/MainScreenData.dart';
import 'package:flutter/material.dart';

typedef _CatalogueResult = ({List<AssetInstrument> items, bool failed});

class GlobalAssetSearch extends StatefulWidget {
  const GlobalAssetSearch({
    super.key,
    this.compact = false,
    this.controller,
    this.repository = const LocalAssetRepository(),
  });
  final bool compact;
  final SearchController? controller;
  final AssetRepository repository;
  @override
  State<GlobalAssetSearch> createState() => _GlobalAssetSearchState();
}

class _GlobalAssetSearchState extends State<GlobalAssetSearch> {
  late final SearchController _controller =
      widget.controller ?? SearchController();
  String? _query;
  Future<_CatalogueResult>? _future;
  @override
  void dispose() {
    if (widget.controller == null) _controller.dispose();
    super.dispose();
  }

  Future<_CatalogueResult> _results(String query) {
    if (query != _query || _future == null) {
      _query = query;
      _future = () async {
        try {
          await Future<void>.delayed(const Duration(milliseconds: 250));
          if (!mounted || _controller.text.trim() != query) {
            return (items: <AssetInstrument>[], failed: false);
          }
          return (items: await widget.repository.search(query), failed: false);
        } catch (_) {
          return (items: <AssetInstrument>[], failed: true);
        }
      }();
    }
    return _future!;
  }

  @override
  Widget build(BuildContext context) => SearchAnchor(
    searchController: _controller,
    isFullScreen: widget.compact,
    viewHintText: 'Название или тикер актива',
    viewBackgroundColor: ColorsApp.surface,
    viewConstraints: widget.compact
        ? null
        : const BoxConstraints(maxHeight: 440),
    shrinkWrap: !widget.compact,
    viewShape: RoundedRectangleBorder(borderRadius: BorderRadius.circular(6)),
    headerTextStyle: const TextStyle(color: ColorsApp.textWhite, fontSize: 16),
    headerHintStyle: const TextStyle(color: ColorsApp.hintGrey, fontSize: 14),
    builder: (context, controller) => widget.compact
        ? IconButton(
            onPressed: controller.openView,
            tooltip: 'Глобальный поиск активов',
            icon: const Icon(Icons.search),
          )
        : SizedBox(
            width: 310,
            child: SearchBar(
              controller: controller,
              onTap: controller.openView,
              onChanged: (_) => controller.openView(),
              hintText: 'Поиск по всем активам',
              leading: const Icon(Icons.search, size: 20),
              constraints: const BoxConstraints(minHeight: 44),
              backgroundColor: const WidgetStatePropertyAll(ColorsApp.surface),
              elevation: const WidgetStatePropertyAll(0),
              textStyle: const WidgetStatePropertyAll(
                TextStyle(color: ColorsApp.textWhite, fontSize: 14),
              ),
              hintStyle: const WidgetStatePropertyAll(
                TextStyle(color: ColorsApp.hintGrey, fontSize: 14),
              ),
              side: const WidgetStatePropertyAll(
                BorderSide(color: ColorsApp.borderGrey),
              ),
              shape: WidgetStatePropertyAll(
                RoundedRectangleBorder(borderRadius: BorderRadius.circular(6)),
              ),
            ),
          ),
    suggestionsBuilder: (context, controller) {
      final query = controller.text.trim();
      if (query.isEmpty) {
        _query = null;
        _future = null;
        return [
          const Padding(
            padding: EdgeInsets.all(20),
            child: Text(
              'Поиск по всему каталогу: акции, облигации и другие активы.\nВведите название или тикер.',
              style: TextStyle(color: ColorsApp.textWhiteGrey, height: 1.5),
            ),
          ),
        ];
      }
      return [
        FutureBuilder<_CatalogueResult>(
          key: ValueKey(query),
          future: _results(query),
          builder: (context, snapshot) {
            if (snapshot.connectionState != ConnectionState.done) {
              return const Padding(
                padding: EdgeInsets.all(24),
                child: Center(child: CircularProgressIndicator()),
              );
            }
            if (snapshot.hasError || snapshot.data?.failed == true) {
              return Padding(
                padding: const EdgeInsets.all(20),
                child: Column(
                  children: [
                    const Text(
                      'Не удалось загрузить каталог',
                      style: TextStyle(color: ColorsApp.textWhite),
                    ),
                    TextButton(
                      onPressed: () {
                        setState(() {
                          _future = null;
                        });
                        controller.closeView(query);
                        controller.openView();
                      },
                      child: const Text('Повторить поиск'),
                    ),
                  ],
                ),
              );
            }
            final items = snapshot.data?.items ?? <AssetInstrument>[];
            if (items.isEmpty)
              return const Padding(
                padding: EdgeInsets.all(20),
                child: Text(
                  'Ничего не найдено. Проверьте название или тикер.',
                  style: TextStyle(color: ColorsApp.textWhiteGrey),
                ),
              );
            return Column(
              crossAxisAlignment: CrossAxisAlignment.stretch,
              children: [
                const Padding(
                  padding: EdgeInsets.fromLTRB(16, 12, 16, 6),
                  child: Text(
                    'Каталог активов',
                    style: TextStyle(color: ColorsApp.hintGrey, fontSize: 12),
                  ),
                ),
                for (final a in items)
                  ListTile(
                    title: Text(
                      a.name,
                      style: const TextStyle(color: ColorsApp.textWhite),
                    ),
                    subtitle: Text(
                      '${a.ticker} · ${a.kindLabel}${a.quantity > 0 ? ' · В портфеле' : ''}',
                      style: const TextStyle(
                        color: ColorsApp.hintGrey,
                        fontSize: 12,
                      ),
                    ),
                    trailing: Text(
                      '${MainScreenData.percent(a.price)} ${a.currency}',
                      style: const TextStyle(color: ColorsApp.textBlue),
                    ),
                    onTap: () {
                      controller.closeView('');
                      Navigator.of(
                        context,
                      ).pushNamed('/asset/${Uri.encodeComponent(a.id)}');
                    },
                  ),
              ],
            );
          },
        ),
      ];
    },
  );
}
