
PRIVATE @Таблица array
PRIVATE @Шаблон  string = '%тест%'
PRIVATE @Ошибка  string = '2026-08-01 12:34:56'

USE 'MS_TEST'
  SELECT Тест = '[MS] Операторы LIKE и BETWEEN'
       , ДатаВремя, СоставнойПростой
    INTO @Таблица
    FROM Справочник.Тестовый
   WHERE Строка LIKE @Шаблон
     --AND ДатаВремя BETWEEN '2026-08-01 12:34:56' AND @Ошибка
END

RETURN @Таблица