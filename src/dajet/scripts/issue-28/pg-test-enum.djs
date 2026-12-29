
PRIVATE @Таблица array

USE 'PG_TEST'
  SELECT Тест = '[PG ENUM VALUE]', *
       , Литерал = CASE WHEN Ссылка = {9576:ca30b684-d215-b0ad-4232-dc9071ec3c2e} THEN 1 ELSE 0 END
       , Значение = Перечисление.ВидНоменклатуры.Товар
    INTO @Таблица
    FROM Перечисление.ВидНоменклатуры
   WHERE Ссылка = Перечисление.ВидНоменклатуры.Товар
END

RETURN @Таблица