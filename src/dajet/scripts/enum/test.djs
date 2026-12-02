
PRIVATE @Таблица array

USE 'MS_TEST'

  SELECT Ссылка, Порядок --, Товар
    INTO @Таблица
    FROM Перечисление.ВидНоменклатуры
   WHERE Ссылка = Перечисление.ВидНоменклатуры.Услуга
   ORDER BY Порядок ASC
END

-- [BINDER] Failed to bind [Column: Товар]

RETURN @Таблица