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

#define BTN_ADG_IN1_ON_FLAG_USB "BtnAdgIn1ON#\n"
#define BTN_ADG_S1_ON_FLAG_USB "BtnAdgS1ON#\n"
#define BTN_ADG_IN1_OFF_FLAG_USB "BtnAdgIn1OFF#\n"
#define BTN_ADG_S1_OFF_FLAG_USB "BtnAdgS1OFF#\n"

#define BTN_ADG_IN2_FLAG_USB "BtnAdgIn2#\n"
#define BTN_ADG_S2_FLAG_USB "BtnAdgS2#\n"
#define BTN_ADG_IN3_FLAG_USB "BtnAdgIn3#\n"
#define BTN_ADG_S3_FLAG_USB "BtnAdgS3#\n"
#define BTN_ADG_IN4_FLAG_USB "BtnAdgIn4#\n"
#define BTN_ADG_S4_FLAG_USB "BtnAdgS4#\n"

void Work_USB();
void Handler_ADC_Event(uint16_t adcData, float adcVoltage);
void Decoder_usb(char *data, uint16_t len);
uint16_t Comparator_Arr(char* arr1, char* arr2, uint16_t len);
//void Work_MSO();
//void Work_USART();
/*-----------------------------------------------------------------------------------------------*/

#endif