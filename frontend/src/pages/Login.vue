<script setup>
defineOptions({ name: 'LoginPage' })
import { ref } from 'vue'
import { useRouter } from 'vue-router'
import { login } from '../api/tickets.js'
const router=useRouter(), username=ref(''), password=ref(''), error=ref(''), busy=ref(false)
async function submit(){error.value='';busy.value=true;try{const r=await login(username.value,password.value);if(!r.ok){error.value='Неверный логин или пароль.';return}await router.push('/')}catch{error.value='Нет связи с API.'}finally{busy.value=false}}
</script>
<template><main><h2>Вход</h2><form class="form" @submit.prevent="submit"><label for="login">Логин</label><input id="login" v-model="username" autocomplete="username" required><label for="password">Пароль</label><input id="password" v-model="password" type="password" autocomplete="current-password" required><p v-if="error" role="alert">{{error}}</p><button :disabled="busy">{{busy?'Входим…':'Войти'}}</button></form></main></template>
<style scoped>.form{display:flex;flex-direction:column;gap:8px;max-width:420px}.form input{padding:9px}.form button{margin-top:8px;padding:10px}</style>
