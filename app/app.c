#include "app.h"

/*-----------------------------------------------------------------------------------------------*/
/*Настройки кода входящего пакета USB*/
uint8_t count_size_buf;
char btn_ON_RELE[SIZE_BUFF_USB] = BTN_ON_RELE_FLAG_USB;
char btn_OFF_RELE[SIZE_BUFF_USB] = BTN_OFF_RELE_FLAG_USB;

char btn_ADC_READ[SIZE_BUFF_USB] = BTN_ADC_READ_FLAG_USB;

char btn_ADC_IN1[SIZE_BUFF_USB] = BTN_ADC_IN1_FLAG_USB; 
char btn_ADC_IN2[SIZE_BUFF_USB] = BTN_ADC_IN2_FLAG_USB;
char btn_ADC_IN3[SIZE_BUFF_USB] = BTN_ADC_IN3_FLAG_USB;
char btn_ADC_IN4[SIZE_BUFF_USB] = BTN_ADC_IN4_FLAG_USB;

char btn_ADG_IN1_ON[SIZE_BUFF_USB] = BTN_ADG_IN1_ON_FLAG_USB;
char btn_ADG_S1_ON[SIZE_BUFF_USB] = BTN_ADG_S1_ON_FLAG_USB;
char btn_ADG_IN1_OFF[SIZE_BUFF_USB] = BTN_ADG_IN1_OFF_FLAG_USB;
char btn_ADG_S1_OFF[SIZE_BUFF_USB] = BTN_ADG_S1_OFF_FLAG_USB;

char btn_ADG_IN2_ON[SIZE_BUFF_USB] = BTN_ADG_IN2_ON_FLAG_USB;
char btn_ADG_S2_ON[SIZE_BUFF_USB] = BTN_ADG_S2_ON_FLAG_USB;
char btn_ADG_IN2_OFF[SIZE_BUFF_USB] = BTN_ADG_IN2_OFF_FLAG_USB;
char btn_ADG_S2_OFF[SIZE_BUFF_USB] = BTN_ADG_S2_OFF_FLAG_USB;

char btn_ADG_IN3_ON[SIZE_BUFF_USB] = BTN_ADG_IN3_ON_FLAG_USB;
char btn_ADG_S3_ON[SIZE_BUFF_USB] = BTN_ADG_S3_ON_FLAG_USB;
char btn_ADG_IN3_OFF[SIZE_BUFF_USB] = BTN_ADG_IN3_OFF_FLAG_USB;
char btn_ADG_S3_OFF[SIZE_BUFF_USB] = BTN_ADG_S3_OFF_FLAG_USB;

char btn_ADG_IN4_ON[SIZE_BUFF_USB] = BTN_ADG_IN4_ON_FLAG_USB;
char btn_ADG_S4_ON[SIZE_BUFF_USB] = BTN_ADG_S4_ON_FLAG_USB;
char btn_ADG_IN4_OFF[SIZE_BUFF_USB] = BTN_ADG_IN4_OFF_FLAG_USB;
char btn_ADG_S4_OFF[SIZE_BUFF_USB] = BTN_ADG_S4_OFF_FLAG_USB;

/*-----------------------------------------------------------------------------------------------*/

/*Настройки портов*/
	GPIO_Structure LED_7 = {.GPIOx = GPIOA, .Pin = PIN7, .Mode = GPIO_MODE_OUTPUT, .Speed = GPIO_SPEED_LOW, .Pull = GPIO_PUPDR_PULLUP};//stm32f407ve
	GPIO_Structure LED_6 = {.GPIOx = GPIOA, .Pin = PIN6, .Mode = GPIO_MODE_OUTPUT, .Speed = GPIO_SPEED_LOW, .Pull = GPIO_PUPDR_PULLUP};//stm32f407ve
	
	GPIO_Structure RELE_ON = {.GPIOx = GPIOA, .Pin = PIN2, .Mode = GPIO_MODE_OUTPUT, .Speed = GPIO_SPEED_LOW, .Pull = GPIO_PUPDR_PULLUP};//PA2
	GPIO_Structure RELE_OFF = {.GPIOx = GPIOA, .Pin = PIN3, .Mode = GPIO_MODE_OUTPUT, .Speed = GPIO_SPEED_LOW, .Pull = GPIO_PUPDR_PULLUP};//PA3
	
	GPIO_Structure ADG_IN1 = {.GPIOx = GPIOE, .Pin = PIN2, .Mode = GPIO_MODE_OUTPUT, .Speed = GPIO_SPEED_LOW, .Pull = GPIO_PUPDR_PULLUP};//PE2
	GPIO_Structure ADG_S1 = {.GPIOx = GPIOE, .Pin = PIN3, .Mode = GPIO_MODE_OUTPUT, .Speed = GPIO_SPEED_LOW, .Pull = GPIO_PUPDR_PULLUP};//PE3
	
	GPIO_Structure ADG_IN2 = {.GPIOx = GPIOE, .Pin = PIN4, .Mode = GPIO_MODE_OUTPUT, .Speed = GPIO_SPEED_LOW, .Pull = GPIO_PUPDR_PULLUP};//PE4
	GPIO_Structure ADG_S2 = {.GPIOx = GPIOE, .Pin = PIN5, .Mode = GPIO_MODE_OUTPUT, .Speed = GPIO_SPEED_LOW, .Pull = GPIO_PUPDR_PULLUP};//PE5
	
	GPIO_Structure ADG_IN3 = {.GPIOx = GPIOE, .Pin = PIN6, .Mode = GPIO_MODE_OUTPUT, .Speed = GPIO_SPEED_LOW, .Pull = GPIO_PUPDR_PULLUP};//PE6
	GPIO_Structure ADG_S3 = {.GPIOx = GPIOC, .Pin = PIN13, .Mode = GPIO_MODE_OUTPUT, .Speed = GPIO_SPEED_LOW, .Pull = GPIO_PUPDR_PULLUP};//PС13
	
	GPIO_Structure ADG_IN4 = {.GPIOx = GPIOC, .Pin = PIN2, .Mode = GPIO_MODE_OUTPUT, .Speed = GPIO_SPEED_LOW, .Pull = GPIO_PUPDR_PULLUP};//PC2
	GPIO_Structure ADG_S4 = {.GPIOx = GPIOC, .Pin = PIN3, .Mode = GPIO_MODE_OUTPUT, .Speed = GPIO_SPEED_LOW, .Pull = GPIO_PUPDR_PULLUP};//PС3
	
	GPIO_Structure IZM_IN1 = {.GPIOx = GPIOC, .Pin = PIN4, .Mode = GPIO_MODE_OUTPUT, .Speed = GPIO_SPEED_LOW, .Pull = GPIO_PUPDR_PULLUP};//PС4
	GPIO_Structure IZM_IN2 = {.GPIOx = GPIOC, .Pin = PIN5, .Mode = GPIO_MODE_OUTPUT, .Speed = GPIO_SPEED_LOW, .Pull = GPIO_PUPDR_PULLUP};//PС5
	GPIO_Structure IZM_IN3 = {.GPIOx = GPIOE, .Pin = PIN7, .Mode = GPIO_MODE_OUTPUT, .Speed = GPIO_SPEED_LOW, .Pull = GPIO_PUPDR_PULLUP};//PE7
	GPIO_Structure IZM_IN4 = {.GPIOx = GPIOE, .Pin = PIN8, .Mode = GPIO_MODE_OUTPUT, .Speed = GPIO_SPEED_LOW, .Pull = GPIO_PUPDR_PULLUP};//PE8

/*-----------------------------------------------------------------------------------------------*/
	
/*флаги*/	
	uint8_t flagOKUSB = 0;
	uint8_t flagUpdateADC = 0;
	uint8_t flagUpdateADC1 = 0;
	
	
/*var для разного*/
uint8_t tst = 0;
//uint8_t tstRele = 0;
float rez_temp = 3;
uint8_t data11[100];

	
	
int main ()
 {
	 
	AHB1_ENABLE_PERIPHERY(RCC_AHB1ENR_GPIOAEN);/*LED2 PA6,LED3 PA7*/
	AHB1_ENABLE_PERIPHERY(RCC_AHB1ENR_GPIOFEN);/*LED0 PF9,LED1 PF10*/
	AHB1_ENABLE_PERIPHERY(RCC_AHB1ENR_GPIOEEN);/*LED0 PF9,LED1 PF10*/
	AHB1_ENABLE_PERIPHERY(RCC_AHB1ENR_GPIOCEN);/*LED0 PF9,LED1 PF10*/

	GPIO_Structure LED_0 = {.GPIOx = GPIOF, .Pin = PIN9, .Mode = GPIO_MODE_OUTPUT, .Speed = GPIO_SPEED_LOW, .Pull = GPIO_PUPDR_PULLUP};//stm32f407zgt6
	GPIO_Structure LED_1 = {.GPIOx = GPIOF, .Pin = PIN10, .Mode = GPIO_MODE_OUTPUT, .Speed = GPIO_SPEED_LOW, .Pull = GPIO_PUPDR_PULLUP};//stm32f407zgt6
	
	GPIO_Init(&LED_7);
	GPIO_Init(&LED_6);
	GPIO_Init(&LED_0);
	GPIO_Init(&LED_1);
	
	/*установим порты*/
	GPIO_Init(&RELE_ON);
	GPIO_Init(&RELE_OFF);
	ODR_0 (&RELE_ON);
	ODR_1 (&RELE_OFF);
	
	GPIO_Init(&ADG_IN1);
	GPIO_Init(&ADG_S1);
	ODR_0 (&ADG_IN1);
	ODR_0 (&ADG_S1);
	
	GPIO_Init(&ADG_IN2);
	GPIO_Init(&ADG_S2);
	ODR_0 (&ADG_IN2);
	ODR_0 (&ADG_S2);
	
	GPIO_Init(&ADG_IN3);
	GPIO_Init(&ADG_S3);
	ODR_0 (&ADG_IN3);
	ODR_0 (&ADG_S3);
	
	GPIO_Init(&ADG_IN4);
	GPIO_Init(&ADG_S4);
	ODR_0 (&ADG_IN4);
	ODR_0 (&ADG_S4);
	
	GPIO_Init(&IZM_IN1);
	ODR_0 (&IZM_IN1);
	
	GPIO_Init(&IZM_IN2);
	ODR_1 (&IZM_IN2);
	
	GPIO_Init(&IZM_IN3);
	ODR_1 (&IZM_IN3);
	
	GPIO_Init(&IZM_IN4);
	ODR_0 (&IZM_IN4);

	/*---------------*/
	
	Connect_Event_ADC(Handler_ADC_Event);
	
	ADC_Init(ADC1);
	Work_USB();
	

while (1)
  {

			ODR_Xor(&LED_7);
			ODR_Xor(&LED_6);
			ODR_Xor(&LED_0);
			ODR_Xor(&LED_1);
			delay_ms (300);
	
  }

return 0;
 }
 /*-----------------------------------------------------------------------------------------------*/
 /*Функция включения USB*/
void Work_USB()
{
  /*--Настройка RCC под USB 48Мгц от 8МГц кварца--*/
  RCC_Oscillator_t osc;
  osc.HSE_State = RCC_HSE_ON;
  osc.HSE_Frequence = 8000000;
  osc.HSI_State = RCC_HSI_ON;
  osc.HSI_CalibrationValue = 30;
  osc.LSI_State = RCC_LSI_ON;

  RCC_Oscillator_Init(&osc);

  RCC_PLL_t pll;
  pll.PLL_State = RCC_PLL_ON;
  pll.PLL_Sourse = RCC_PLLSOURCE_HSE;//HSI 1-1,HSE 1-3
  pll.PLL_M = 4;
  pll.PLL_N = 168;
  pll.PLL_P = 2;
  pll.PLL_Q = 7;

  RCC_PLL_Init(&pll);

  RCC_Sysclk_t sysclk;
  sysclk.SYSCLK_Sourse = RCC_SYSCLK_SOURCE_PLL;
  sysclk.AHB_Divider = RCC_AHB_DIV1;

  RCC_Sysclk_Init(&sysclk, &osc, &pll);

  /*--Инициализация USB--*/
  AHB2_ENABLE_PERIPHERY(RCC_AHB2ENR_OTGFSEN);//включим OTGFS

  __disable_irq ();

  USB_Init_GPIO();

  USB_Init_Reg();
	
  __enable_irq ();
	
	
}

/*-----------------------------------------------------------------------------------------------*/
/*Обработчик USB по прерыванию*/
uint32_t USB_Handler_Recieve_data(uint16_t length)
{
	
  /*Принять*/
  uint8_t *data = EndPoint[1].rxBuffer_ptr;
  char in_usb_data[SIZE_BUFF_USB];

  for (uint32_t i = 0; i < length; i++)
    {
      in_usb_data[i] = data[i];
    }
		
	Decoder_usb(in_usb_data,length);

  /*Передать*/
  //USB_send_data(in_usb_data, length); //для тестов

  return length;
}

/*-----------------------------------------------------------------------------------------------*/

void Handler_ADC_Event(uint16_t adcData, float adcVoltage)
{
  char buff_str_temp[50];

  sprintf(buff_str_temp, "Volt=%.3fV", adcVoltage);

  for (uint32_t i = 0; i < 15; i++)
    {
      data11[i] = buff_str_temp[i];
    }
}

/*-----------------------------------------------------------------------------------------------*/
void Decoder_usb(char *data, uint16_t len)
{

	char in_usb_data[SIZE_BUFF_USB];

  for (uint32_t i = 0; i < len; i++)
    {
      in_usb_data[i] = data[i];
    }

		/*Реле*/
		if (Comparator_Arr(btn_ON_RELE, in_usb_data, len))
    {/*вынести в метод*/
			flagOKUSB = 1;
      ODR_1(&RELE_ON);
			delay_ms(10);	
			ODR_0(&RELE_ON);
			ODR_0(&RELE_OFF);
			Enable_ADC();
    }
		
		if (Comparator_Arr(btn_OFF_RELE, in_usb_data, len))
    {/*вынести в метод*/
			flagOKUSB = 0;
			ODR_0(&RELE_ON);
			ODR_1(&RELE_OFF);
			delay_ms(10);
			ODR_0(&RELE_OFF);
			Enable_ADC();
    }
		
		/*АЦП*/
		if (Comparator_Arr(btn_ADC_READ, in_usb_data, len))
    {/*вынести в метод*/
			ODR_Xor(&LED_7);
			ODR_Xor(&LED_6);
			Enable_ADC();
			USB_send_data(data11, len);
    }
		
		if (Comparator_Arr(btn_ADC_IN1, in_usb_data, len))
    {/*вынести в метод*/
			ODR_1 (&IZM_IN1);/*1=1 0=0*/
			ODR_1 (&IZM_IN2);/*1=0 0=1*/
			ODR_1 (&IZM_IN3);/*1=0 0=1*/
			ODR_0 (&IZM_IN4);/*1=1 0=0*/
			
			ODR_Xor(&LED_7);
			ODR_Xor(&LED_6);
			Enable_ADC();
    }
		
		if (Comparator_Arr(btn_ADC_IN2, in_usb_data, len))
    {/*вынести в метод*/
			ODR_0 (&IZM_IN1);/*1=1 0=0*/
			ODR_0 (&IZM_IN2);/*1=0 0=1*/
			ODR_1 (&IZM_IN3);/*1=0 0=1*/
			ODR_0 (&IZM_IN4);/*1=1 0=0*/
			
			ODR_Xor(&LED_7);
			ODR_Xor(&LED_6);
			Enable_ADC();
    }
		
		if (Comparator_Arr(btn_ADC_IN3, in_usb_data, len))
    {/*вынести в метод*/
			ODR_0 (&IZM_IN1);/*1=1 0=0*/
			ODR_1 (&IZM_IN2);/*1=0 0=1*/
			ODR_0 (&IZM_IN3);/*1=0 0=1*/
			ODR_0 (&IZM_IN4);/*1=1 0=0*/
			
			ODR_Xor(&LED_7);
			ODR_Xor(&LED_6);
			Enable_ADC();
    }
		
		if (Comparator_Arr(btn_ADC_IN4, in_usb_data, len))
    {/*вынести в метод*/
			ODR_0 (&IZM_IN1);/*1=1 0=0*/
			ODR_1 (&IZM_IN2);/*1=0 0=1*/
			ODR_1 (&IZM_IN3);/*1=0 0=1*/
			ODR_1 (&IZM_IN4);/*1=1 0=0*/
			
			ODR_Xor(&LED_7);
			ODR_Xor(&LED_6);
			Enable_ADC();
    }
		
		/*Каналы*/
		if (Comparator_Arr(btn_ADG_IN1_ON, in_usb_data, len))
    {/*вынести в метод*/
			ODR_1 (&ADG_IN1);
			ODR_Xor(&LED_7);
			ODR_Xor(&LED_6);
			Enable_ADC();
    }
		
		if (Comparator_Arr(btn_ADG_S1_ON, in_usb_data, len))
    {/*вынести в метод*/
			ODR_1 (&ADG_S1);
			ODR_Xor(&LED_7);
			ODR_Xor(&LED_6);
			Enable_ADC();
    }
		
		if (Comparator_Arr(btn_ADG_IN1_OFF, in_usb_data, len))
    {/*вынести в метод*/
			ODR_0 (&ADG_IN1);
			ODR_Xor(&LED_7);
			ODR_Xor(&LED_6);
			Enable_ADC();
    }
		
		if (Comparator_Arr(btn_ADG_S1_OFF, in_usb_data, len))
    {/*вынести в метод*/
			ODR_0 (&ADG_S1);
			ODR_Xor(&LED_7);
			ODR_Xor(&LED_6);
			Enable_ADC();
    }
		/*-*/
		if (Comparator_Arr(btn_ADG_IN2_ON, in_usb_data, len))
    {/*вынести в метод*/
			ODR_1 (&ADG_IN2);
			ODR_Xor(&LED_7);
			ODR_Xor(&LED_6);
			Enable_ADC();
    }
		
		if (Comparator_Arr(btn_ADG_S2_ON, in_usb_data, len))
    {/*вынести в метод*/
			ODR_1 (&ADG_S2);
			ODR_Xor(&LED_7);
			ODR_Xor(&LED_6);
			Enable_ADC();
    }
		
		if (Comparator_Arr(btn_ADG_IN2_OFF, in_usb_data, len))
    {/*вынести в метод*/
			ODR_0 (&ADG_IN2);
			ODR_Xor(&LED_7);
			ODR_Xor(&LED_6);
			Enable_ADC();
    }
		
		if (Comparator_Arr(btn_ADG_S2_OFF, in_usb_data, len))
    {/*вынести в метод*/
			ODR_0 (&ADG_S2);
			ODR_Xor(&LED_7);
			ODR_Xor(&LED_6);
			Enable_ADC();
    }
		/*-*/
		if (Comparator_Arr(btn_ADG_IN3_ON, in_usb_data, len))
    {/*вынести в метод*/
			ODR_1 (&ADG_IN3);
			ODR_Xor(&LED_7);
			ODR_Xor(&LED_6);
			Enable_ADC();
    }
		
		if (Comparator_Arr(btn_ADG_S3_ON, in_usb_data, len))
    {/*вынести в метод*/
			ODR_1 (&ADG_S3);
			ODR_Xor(&LED_7);
			ODR_Xor(&LED_6);
			Enable_ADC();
    }
		
		if (Comparator_Arr(btn_ADG_IN3_OFF, in_usb_data, len))
    {/*вынести в метод*/
			ODR_0 (&ADG_IN3);
			ODR_Xor(&LED_7);
			ODR_Xor(&LED_6);
			Enable_ADC();
    }
		
		if (Comparator_Arr(btn_ADG_S3_OFF, in_usb_data, len))
    {/*вынести в метод*/
			ODR_0 (&ADG_S3);
			ODR_Xor(&LED_7);
			ODR_Xor(&LED_6);
			Enable_ADC();
    }
		/*-*/
		if (Comparator_Arr(btn_ADG_IN4_ON, in_usb_data, len))
    {/*вынести в метод*/
			ODR_1 (&ADG_IN4);
			ODR_Xor(&LED_7);
			ODR_Xor(&LED_6);
			Enable_ADC();
    }
		
		if (Comparator_Arr(btn_ADG_S4_ON, in_usb_data, len))
    {/*вынести в метод*/
			ODR_1 (&ADG_S4);
			ODR_Xor(&LED_7);
			ODR_Xor(&LED_6);
			Enable_ADC();
    }
		
		if (Comparator_Arr(btn_ADG_IN4_OFF, in_usb_data, len))
    {/*вынести в метод*/
			ODR_0 (&ADG_IN4);
			ODR_Xor(&LED_7);
			ODR_Xor(&LED_6);
			Enable_ADC();
    }
		
		if (Comparator_Arr(btn_ADG_S4_OFF, in_usb_data, len))
    {/*вынести в метод*/
			ODR_0 (&ADG_S4);
			ODR_Xor(&LED_7);
			ODR_Xor(&LED_6);
			Enable_ADC();
    }

}

uint16_t Comparator_Arr(char* arr1, char* arr2, uint16_t len)
{
  for (uint16_t i = 0; i < len; i++)
    {

      if (arr1[i] != arr2[i])
        {
          return 0;
        }
    }

  return 1;
}