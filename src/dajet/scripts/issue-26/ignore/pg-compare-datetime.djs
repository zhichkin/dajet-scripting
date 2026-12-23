
PRIVATE @Запись     object
PRIVATE @ДатаОшибка string   = '2026-08-01 12:34:56'
PRIVATE @ДатаУспех  datetime = '2026-08-01 12:34:56'

USE 'PG_TEST'
  SELECT Тест = '[PG] Сравнение даты'
       , Параметр = CASE WHEN ДатаВремя = @ДатаУспех THEN 'Успех' ELSE 'Ошибка' END
       , Литерал  = CASE WHEN '2026-08-01T12:34:56' = @ДатаУспех THEN 'Успех' ELSE 'Ошибка' END
    INTO @Запись
    FROM Справочник.Тестовый
   WHERE ДатаВремя = @ДатаУспех
      --OR ДатаВремя = @ДатаОшибка
END

RETURN @Запись