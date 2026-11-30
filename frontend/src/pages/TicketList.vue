<script setup>
import {onMounted,ref} from 'vue';import TicketTable from '../components/TicketTable.vue';import {items} from '../ticketsStore.js';import {getTickets,getMe,getElectricians,assignTicket,changeTicketStatus} from '../api/tickets.js'
const loading=ref(false),error=ref(''),role=ref(''),electricians=ref([])
async function loadTickets(){loading.value=true;error.value='';try{const me=await getMe();if(me.ok)role.value=(await me.json()).role;const r=await getTickets();if(!r.ok){error.value=r.status===401?'Войдите в систему для просмотра заявок.':'Не удалось загрузить заявки.';return}items.value=await r.json();if(role.value==='Dispatcher'){const er=await getElectricians();if(er.ok)electricians.value=await er.json()}}catch{error.value='Нет связи. Проверьте адрес API.'}finally{loading.value=false}}
async function update(action,item,value){const r=action==='assign'?await assignTicket(item.id,Number(value)):await changeTicketStatus(item.id,value);if(!r.ok){error.value='Изменение не сохранено. Проверьте права и допустимость действия.';return}await loadTickets()}
onMounted(loadTickets)
</script>
<template><main><h2>Заявки на повреждение кабеля</h2><p v-if="loading">Загружаю заявки…</p><p v-else-if="error" role="alert">{{error}} <button @click="loadTickets">Повторить</button></p><p v-else-if="items.length===0">Заявок пока нет.</p><TicketTable v-else :items="items" :role="role" :electricians="electricians" @assign="(item,id)=>update('assign',item,id)" @status="(item,status)=>update('status',item,status)" /></main></template>
