<script setup>
import {ref,onMounted} from 'vue';import {getMe,logout} from '../api/tickets.js'
const user=ref(null)
onMounted(async()=>{try{const r=await getMe();if(r.ok)user.value=await r.json()}catch{user.value=null}})
async function signOut(){await logout();user.value=null;location.href='/login'}
</script>
<template><header class="topbar"><h1>Учёт повреждений кабеля</h1><nav class="nav"><router-link to="/">Список</router-link><router-link v-if="user?.role==='Dispatcher'" to="/new">Создать</router-link><router-link v-if="!user" to="/login">Вход</router-link><button v-else @click="signOut">{{user.login}} · Выйти</button></nav></header></template>
<style scoped>.topbar{display:flex;justify-content:space-between;align-items:center;border-bottom:1px solid #ddd;padding-bottom:12px;margin-bottom:24px}h1{font-size:20px;margin:0}.nav{display:flex;gap:15px}.nav a{text-decoration:none;color:#2a6df4;font-weight:bold}</style>
