import 'package:atlas/Configurations/Configuration.dart';
import 'package:atlas/Helpers/FunctionResult.dart';
import 'package:atlas/Modules/Auth/Model/AuthModel.dart';
import 'package:dio/dio.dart';
import 'package:atlas/Helpers/CookieHelpers.dart';

class AuthService {
  ApiClient apiClient = ApiClient();

  Future<FunctionResult> login(AuthModel model, bool saveToken) async {
    try {
      final controller = Configuration.localSource.getController("login").path;
      final response = await apiClient.dio.post(
        controller,
        data: model.toJson(),
      );

      if (response.statusCode == 200) {
        final token = response.data['token'];
        if (token is! String || token.isEmpty) {
          return FunctionResult(false, Error: 'Сервер не вернул JWT.');
        }
        CookieHelpers.SetToken(token, rememberMe: saveToken);
        return FunctionResult(true);
      } else if (response.statusCode == 403 || response.statusCode == 404)
        return FunctionResult(false, Error: "Неверный логин или пароль");
      else
        return FunctionResult(
          false,
          Error: "Упс, что-то пошло не так " + response.statusCode.toString(),
        );
    } on DioException catch (ex) {
      if (ex.response?.statusCode == 403 || ex.response?.statusCode == 404) {
        return FunctionResult(false, Error: 'Неверный логин или пароль');
      }
      return FunctionResult(false, Error: _requestError(ex));
    } catch (_) {
      return FunctionResult(
        false,
        Error: 'Не удалось войти. Попробуйте ещё раз.',
      );
    }
  }

  Future<FunctionResult> register(AuthModel model) async {
    try {
      final controller = Configuration.localSource
          .getController("register")
          .path;
      final response = await apiClient.dio.post(
        controller,
        data: model.toJson(),
      );

      if (response.statusCode == 200)
        return FunctionResult(true);
      else if (response.statusCode == 400)
        return FunctionResult(false, Error: "Такой пользователь уже есть");
      else
        return FunctionResult(
          false,
          Error: "Упс, что-то пошло не так " + response.statusCode.toString(),
        );
    } on DioException catch (ex) {
      if (ex.response?.statusCode == 400) {
        return FunctionResult(false, Error: 'Такой пользователь уже есть');
      }
      return FunctionResult(false, Error: _requestError(ex));
    } catch (_) {
      return FunctionResult(
        false,
        Error: 'Не удалось зарегистрироваться. Попробуйте ещё раз.',
      );
    }
  }

  String _requestError(DioException error) {
    switch (error.type) {
      case DioExceptionType.connectionError:
      case DioExceptionType.connectionTimeout:
      case DioExceptionType.sendTimeout:
      case DioExceptionType.receiveTimeout:
        return 'Не удалось связаться с сервером. Попробуйте ещё раз.';
      default:
        return 'Ошибка сервера. Попробуйте позже.';
    }
  }
}
