
PRIVATE @Таблица array
DECLARE @Ссылка  entity = '{57:b188019a-2c11-178f-11f1-fb904a332683}'

SET @Ссылка = ENTITY(57, UUIDDB('4a332683-fb90-11f1-9a01-88b1112c8f17'))

USE 'MS_TEST'
  SELECT Тест = '[MS] Сравнение union', Ссылка, Ссылка1С = UUID1C(Ссылка)
       , ДатаВремя, СоставнойПростой
       , СоставнойМногоСсылок, Формат1С = UUID1C(СоставнойМногоСсылок)
    INTO @Таблица
    FROM Справочник.Тестовый
   WHERE Ссылка = UUIDDB('50e7ec5b-fb90-11f1-9a01-88b1112c8f17')
     AND СоставнойМногоСсылок = @Ссылка
     AND Ссылка IS NOT NULL
END

IF NOT ROW_COUNT() = 1 THEN THROW '[ERROR] Сравнение union' END

RETURN @Таблица