
PRIVATE @Таблица array
DECLARE @uuid    uuid   =    'b188019a-2c11-178f-11f1-fb9050e7ec5b'
DECLARE @Ссылка  entity = {53:b188019a-2c11-178f-11f1-fb9050e7ec5b}

USE 'MS_TEST'
  SELECT TOP 1 Тест = '[MS] ENTITY literal'
       , Параметры = CASE WHEN @uuid = @Ссылка THEN 1 ELSE 0 END
       , Литерал_uuid   = CASE WHEN 'b188019a-2c11-178f-11f1-fb9050e7ec5b' = @uuid THEN 1 ELSE 0 END
       , Литерал_entity = CASE WHEN {53:b188019a-2c11-178f-11f1-fb9050e7ec5b} = @Ссылка THEN 1 ELSE 0 END
    INTO @Таблица
    FROM Справочник.Тестовый
   WHERE Ссылка = {53:b188019a-2c11-178f-11f1-fb9050e7ec5b} --@uuid --@Ссылка --'b188019a-2c11-178f-11f1-fb9050e7ec5b'
END

RETURN @Таблица