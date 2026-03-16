<template>
  <div class="mb-3">
    <label class="form-label">{{ label }}</label>

    <!-- Select input -->

    <!-- Normal input for text, number, date -->
    <input
      :type="type"
      :value="value"
      @input="updateValue"
      class="form-control"
      :class="customClass"
      v-bind="$attrs"
    />
  </div>
</template>

<script>
export default {
  name: "BaseInput",

  inheritAttrs: false,

  props: {
    label: String,

    type: {
      type: String,
      default: "text",
    },

    value: [String, Number, Boolean, null],

    customClass: [String, Object, Array],
  },

  methods: {
    updateValue(event) {
      let val = event.target.value;

      this.$emit("input", val);
    },
  },
};
</script>
