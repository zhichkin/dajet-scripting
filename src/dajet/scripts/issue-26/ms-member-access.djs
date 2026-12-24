
PRIVATE @Таблица array
PRIVATE @Объект  object

USE 'MS_TEST'

  SELECT TOP 1 Ссылка, Код INTO @Объект FROM Справочник.Тестовый

  SELECT Тест = '[MS] Сравнение @Объект.Ссылка'
       , Ссылка, Ссылка1С = UUID1C(Ссылка), Наименование
    INTO @Таблица
    FROM Справочник.Тестовый
   WHERE Ссылка = @Объект.Ссылка
     AND Код BETWEEN @Объект.Код AND '000000003'
END

IF NOT ROW_COUNT() = 1 THEN THROW '[ERROR] Сравнение array' END

RETURN @Таблица