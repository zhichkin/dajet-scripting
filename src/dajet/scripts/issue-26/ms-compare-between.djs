
PRIVATE @Запись     object
PRIVATE @ДатаСтрока string   = '2026-08-01 12:34:56'
PRIVATE @ДатаУспех  datetime = '2026-08-01 12:34:56'

-- {53:b188019a-2c11-178f-11f1-fb9050e7ec5b}
-- AND Ссылка = UUIDDB('b188019a-2c11-178f-11f1-fb9050e7ec5b')

USE 'MS_TEST'
  SELECT Тест = '[MS] BETWEEN', Ссылка, ДатаВремя, СоставнойПростой
    INTO @Запись
    FROM Справочник.Тестовый
   WHERE 'b' BETWEEN 'a' AND 'c'
     AND 2 BETWEEN 1 AND 3.0
     AND ДатаВремя BETWEEN '2026-08-01T12:34:56' AND @ДатаУспех
END

IF NOT ROW_COUNT() = 1 THEN THROW '[ERROR] Сравнение даты' END

RETURN @Запись