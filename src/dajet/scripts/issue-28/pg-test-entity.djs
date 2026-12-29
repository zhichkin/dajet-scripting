
PRIVATE @Таблица array
DECLARE @uuid    uuid   =      'b188019a-2c11-178f-11f1-fb9658bd3d99'
DECLARE @Ссылка  entity = {9023:b188019a-2c11-178f-11f1-fb9658bd3d99}

USE 'PG_TEST'
  SELECT TOP 1 Тест = '[PG] ENTITY literal'
       , Ссылка
       , Параметры      = CASE WHEN @uuid = @Ссылка THEN 1 ELSE 0 END
       , Литерал_uuid   = CASE WHEN 'b188019a-2c11-178f-11f1-fb9658bd3d99' = @uuid THEN 1 ELSE 0 END
       , Литерал_entity = CASE WHEN {9023:b188019a-2c11-178f-11f1-fb9658bd3d99} = @Ссылка THEN 1 ELSE 0 END
    INTO @Таблица
    FROM Справочник.Тестовый
   WHERE Ссылка = {9023:b188019a-2c11-178f-11f1-fb9658bd3d99} --@Ссылка --@uuid --'b188019a-2c11-178f-11f1-fb9658bd3d99'
END

RETURN @Таблица