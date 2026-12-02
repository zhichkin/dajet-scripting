
PRIVATE @Таблица array

USE 'PG_TEST'

  SELECT Ссылка, Порядок --Товар
    INTO @Таблица
    FROM Перечисление.ВидНоменклатуры
   ORDER BY Порядок ASC
END

-- Incorrect syntax near the keyword 'FROM'.
-- 'Товар' - существующее значение перечисления.

RETURN @Таблица