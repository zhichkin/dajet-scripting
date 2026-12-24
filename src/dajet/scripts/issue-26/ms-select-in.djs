
PRIVATE @Таблица array
DECLARE @Массив  array(string) = ['000000001','000000002','000000003']

USE 'MS_TEST'
  SELECT Тест = '[MS] Сравнение subquery', Ссылка, Ссылка1С = UUID1C(Ссылка)
       , ДатаВремя, СоставнойПростой
       , СоставнойМногоСсылок, Формат1С = UUID1C(СоставнойМногоСсылок)
    INTO @Таблица
    FROM Справочник.Тестовый
   WHERE Ссылка = UUIDDB('50e7ec5b-fb90-11f1-9a01-88b1112c8f17')
     AND Код IN (SELECT Фильтр.Код FROM Справочник.Тестовый AS Фильтр)
     AND Код IN ('000000001','000000002','000000003')
END

IF NOT ROW_COUNT() = 1 THEN THROW '[ERROR] Сравнение array' END

RETURN @Таблица