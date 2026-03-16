import Vue from 'vue'
import App from './App.vue'
import router from './router'
import store from './store'
import 'bootstrap/dist/js/bootstrap.bundle.min.js'
import './assets/scss/main.scss'
import Toast from "vue-toastification"
import "vue-toastification/dist/index.css"
console.log('Vuex store in main.js:', store)
console.log('Available mutations in store:', Object.keys(store._mutations))
Vue.use(Toast, {
  position: "top-right",
  timeout: 3000,
   closeOnClick: true,
  pauseOnHover: true,
  draggable: true,
  hideProgressBar: false
})

Vue.config.productionTip = false

new Vue({
  router,
  store,
  render: h => h(App)
}).$mount('#app')
