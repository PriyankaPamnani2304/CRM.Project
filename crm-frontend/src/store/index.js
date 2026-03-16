import Vue from 'vue'
import Vuex from 'vuex'

Vue.use(Vuex)

export default new Vuex.Store({
   state: {
  user: null,
  token: localStorage.getItem("token") || null,
  loadingUser: true
},

mutations: {
  setUser(state, user) {
    state.user = user;
  },
  setToken(state, token) {
    state.token = token;
  },
  logout(state) {
    state.user = null;
    state.token = null;
  },
  startLoadingUser(state) {
    state.loadingUser = true;
  },
  stopLoadingUser(state) {
    state.loadingUser = false;
  }
}
})