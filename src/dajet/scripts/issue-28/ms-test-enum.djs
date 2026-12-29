
PRIVATE @Таблица array

USE 'MS_TEST'
  SELECT Тест = '[MS ENUM VALUE]', *
       , Литерал = CASE WHEN Ссылка = {78:dd3a47b4-c711-a45f-4c3a-353de73c7931} THEN 1 ELSE 0 END
       , Значение = Перечисление.ВидНоменклатуры.Товар
    INTO @Таблица
    FROM Перечисление.ВидНоменклатуры
   WHERE Ссылка = Перечисление.ВидНоменклатуры.Товар
END

RETURN @Таблица