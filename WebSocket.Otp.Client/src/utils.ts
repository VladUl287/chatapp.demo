import type { InjectionKey } from "vue";
import type { WsClient } from "websockets.otp.js/client";

export const ClientKey: InjectionKey<WsClient> = Symbol('Client')
