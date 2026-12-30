
PRIVATE @Таблица array
PRIVATE @uuid    uuid   =    'b188019a-2c11-178f-11f2-0447c4972f30'
PRIVATE @Ссылка  entity = {72:b188019a-2c11-178f-11f2-0447c4972f30}

USE 'MS_TEST'
  SELECT Тест = '[MS UUIDDB function]', *
       , Формат1С = UUID1C(Регистратор)
       , ФорматБД = UUIDDB('c4972f30-0447-11f2-9a01-88b1112c8f17') -- ERROR: Unable to cast object of type 'System.Byte[]' to type 'System.Guid'.
    INTO @Таблица
    FROM РегистрНакопления.Остатки
   WHERE Регистратор = UUIDDB('c4972f30-0447-11f2-9a01-88b1112c8f17') --{72:b188019a-2c11-178f-11f2-0447c4972f30} -- @uuid --'b188019a-2c11-178f-11f2-0447c4972f30' -- UUIDDB('c4972f30-0447-11f2-9a01-88b1112c8f17')
END

RETURN @Таблица