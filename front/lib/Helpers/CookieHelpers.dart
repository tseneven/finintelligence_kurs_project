import 'package:web/web.dart' as web;

class CookieHelpers {
  static const _authName = 'finintelligence_session';
  static const _brokerName = 'finintelligence_tinvest';

  static void _set(String name, String value, {int? maxAge}) {
    final secure = web.window.location.protocol == 'https:' ? '; Secure' : '';
    final lifetime = maxAge == null ? '' : '; Max-Age=$maxAge';
    web.document.cookie =
        '$name=${Uri.encodeComponent(value)}; Path=/; SameSite=Lax$lifetime$secure';
  }

  static String _get(String name) {
    for (final part in web.document.cookie.split(';')) {
      final cookie = part.trim();
      if (cookie.startsWith('$name=')) {
        try {
          return Uri.decodeComponent(cookie.substring(name.length + 1));
        } on FormatException {
          return '';
        }
      }
    }
    return '';
  }

  static void SetToken(String token, {bool rememberMe = false}) {
    RemoveBrokerToken();
    _set(_authName, token, maxAge: rememberMe ? 3600 : null);
  }

  static String GetToken() => _get(_authName);
  static bool HasToken() => GetToken().isNotEmpty;
  static void SetBrokerToken(String token) => _set(_brokerName, token);
  static String GetBrokerToken() => _get(_brokerName);
  static void RemoveBrokerToken() => _set(_brokerName, '', maxAge: 0);

  static void RemoveToken() {
    _set(_authName, '', maxAge: 0);
    RemoveBrokerToken();
  }
}
