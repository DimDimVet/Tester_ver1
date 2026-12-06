#ifndef APP_H_
#define APP_H_

/*-----------------------------------------------------------------------------------------------*/

#include <string.h>
#include "GPIO_STM32F407.h"
#include "RCC_STM32F407.h"
#include "USB_FS_STM32F407.h"
#include "ADC.h"
#include "events.h"

/*-----------------------------------------------------------------------------------------------*/
/*Служебные деФАЙНЫ*/
/*Размер буфера*/
#define SIZE_BUFF_USB 36
/*Конец строчного пакета*/
#define STOP_FLAG_USB '#'
/*значение пакета*/
#define BTN_ON_RELE_FLAG_USB "BtnOnRELE#\n"
#define BTN_OFF_RELE_FLAG_USB "BtnOffRELE#\n"

#define BTN_ADC_READ_FLAG_USB "BtnADCRead#\n"

#define BTN_ADC_IN1_FLAG_USB "BtnADCIN1#\n"
#define BTN_ADC_IN2_FLAG_USB "BtnADCIN2#\n"
#define BTN_ADC_IN3_FLAG_USB "BtnADCIN3#\n"
#define BTN_ADC_IN4_FLAG_USB "BtnADCIN4#\n"

#define BTN_ADG_IN1_ON_FLAG_USB "BtnAdgIn1ON#\n"
#define BTN_ADG_S1_ON_FLAG_USB "BtnAdgS1ON#\n"
#define BTN_ADG_IN1_OFF_FLAG_USB "BtnAdgIn1OFF#\n"
#define BTN_ADG_S1_OFF_FLAG_USB "BtnAdgS1OFF#\n"

#define BTN_ADG_IN2_ON_FLAG_USB "BtnAdgIn2ON#\n"
#define BTN_ADG_S2_ON_FLAG_USB "BtnAdgS2ON#\n"
#define BTN_ADG_IN2_OFF_FLAG_USB "BtnAdgIn2OFF#\n"
#define BTN_ADG_S2_OFF_FLAG_USB "BtnAdgS2OFF#\n"

#define BTN_ADG_IN3_ON_FLAG_USB "BtnAdgIn3ON#\n"
#define BTN_ADG_S3_ON_FLAG_USB "BtnAdgS3ON#\n"
#define BTN_ADG_IN3_OFF_FLAG_USB "BtnAdgIn3OFF#\n"
#define BTN_ADG_S3_OFF_FLAG_USB "BtnAdgS3OFF#\n"

#define BTN_ADG_IN4_ON_FLAG_USB "BtnAdgIn4ON#\n"
#define BTN_ADG_S4_ON_FLAG_USB "BtnAdgS4ON#\n"
#define BTN_ADG_IN4_OFF_FLAG_USB "BtnAdgIn4OFF#\n"
#define BTN_ADG_S4_OFF_FLAG_USB "BtnAdgS4OFF#\n"

void Work_USB();
void Handler_ADC_Event(uint16_t adcData, float adcVoltage);
void Decoder_usb(char *data, uint16_t len);
uint16_t Comparator_Arr(char* arr1, char* arr2, uint16_t len);
//void Work_MSO();
//void Work_USART();
/*-----------------------------------------------------------------------------------------------*/

#endif